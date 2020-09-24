using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;
using Pros.RSM.Business.Models.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace Pros.RSM.Data.DBContext
{
    public partial class RSMContext
    {


        public override int SaveChanges()
        {
            ApplyAuditInformation();
            return base.SaveChanges();
        }

        private void ApplyAuditInformation()
        {
            int UserKey = 0;

            foreach (var auditableEntity in ChangeTracker.Entries<IAuditable>())
            {

                UserKey = DbConstants.User.UserKey;
                if (UserKey != 0)
                {
                    //int UserKey = 1;
                    if (auditableEntity.State == EntityState.Added ||
                        auditableEntity.State == EntityState.Modified || auditableEntity.State == EntityState.Deleted)
                    {

                        // implementation may change based on the useage scenario, this
                        // sample is for forma authentication.


                        //Harshal TO DO - Uncomment below line and use it in auditing fields
                        //string currentUser = HttpContext.Current.User.Identity.Name;

                        // modify updated date and updated by column for 
                        // adds of updates.
                        if (auditableEntity.State == EntityState.Modified)
                        {
                            auditableEntity.Entity.ModifiedDate = DateTimeUTC.Now;
                            auditableEntity.Entity.ModifiedBy = UserKey;
                        }
                        // pupulate created date and created by columns for
                        // newly added record.
                        if (auditableEntity.State == EntityState.Added)
                        {
                            auditableEntity.Entity.CreatedDate = DateTimeUTC.Now;
                            auditableEntity.Entity.CreatedBy = UserKey;
                        }
                        else
                        {
                            // we also want to make sure that code is not inadvertly
                            // modifying created date and created by columns 
                            auditableEntity.Property(p => p.CreatedDate).IsModified = false;
                            auditableEntity.Property(p => p.CreatedBy).IsModified = false;
                        }

                    }
                }
            }

            foreach (var auditableEntity in ChangeTracker.Entries<ICompany>())
            {
                if (DbConstants.User.CompanyKey != 0)
                {

                    if (auditableEntity.State == EntityState.Added && auditableEntity.Entity.CompanyKey == null)
                    {

                        auditableEntity.Entity.CompanyKey = DbConstants.User.CompanyKey;

                    }
                }
            }
            AuditableLog(UserKey);

        }
        private void AuditableLog(int UserKey)
        {
            List<string> AvoidEntities = new List<string> { };

            this.Audit.AddRange(ChangeTracker.Entries().Where(p => p.State == EntityState.Modified && !AvoidEntities.Contains(this.Model.FindEntityType(p.Entity.GetType()).Name)).Select(x => new Audit
            {
                TableName = this.Model.FindEntityType(x.Entity.GetType()).Relational().TableName,
                ActionName = x.State.ToString(),
                PrimaryKey = GetPrimaryKeyValue(x).ToString(),
                ChangedValues = GetValuesString(x, x.OriginalValues, x.CurrentValues),
                AddedBy = UserKey,
                DateAdded = DateTimeUTC.Now
            }).ToList());
            this.Audit.AddRange(ChangeTracker.Entries().Where(p => p.State == EntityState.Deleted && !AvoidEntities.Contains(this.Model.FindEntityType(p.Entity.GetType()).Name)).Select(x => new Audit
            {
                TableName = this.Model.FindEntityType(x.Entity.GetType()).Relational().TableName,
                ActionName = x.State.ToString(),
                PrimaryKey = GetPrimaryKeyValue(x).ToString(),
                ChangedValues = GetValuesString(x, x.OriginalValues),
                AddedBy = UserKey,
                DateAdded = DateTimeUTC.Now
            }).ToList());

        }

        object GetPrimaryKeyValue(EntityEntry entry)
        {
            return entry.Metadata.FindPrimaryKey()
              .Properties
              .Select(p => entry.Property(p.Name).CurrentValue)
              .SingleOrDefault();
            //var objectStateEntry = ((IObjectContextAdapter)this).ObjectContext.ObjectStateManager.GetObjectStateEntry(entry.Entity);
            //return objectStateEntry.EntityKey.EntityKeyValues[0].Value;
        }

        string GetValuesString(EntityEntry entry, PropertyValues oldValues, PropertyValues newValues)
        {
            List<string> AvoidColumns = typeof(IAuditable).GetProperties().Select(x => x.Name).ToList();
            var sb = oldValues.Properties.Where(x => !AvoidColumns.Contains(x.Name) && (entry.Property(x.Name).IsModified)).Select(x => new { x.Name, OldValue = oldValues[x], NewValue = (newValues != null ? newValues[x] : null) }).ToList();
            //var serializer = new JavaScriptSerializer();
            string json = JsonConvert.SerializeObject(sb, Formatting.Indented);
            //string json = serializer.Serialize(sb);
            return json;
        }
        string GetValuesString(EntityEntry entry, PropertyValues oldValues)
        {
            var sb = oldValues.Properties.Where(x => (entry.State == EntityState.Deleted)).Select(x => new { x.Name, OldValue = oldValues[x] }).ToList();
            //var serializer = new JavaScriptSerializer();
            //string json = serializer.Serialize(sb);
            string json = JsonConvert.SerializeObject(sb, Formatting.Indented);
            //string json = serializer.Serialize(sb);
            return json;

        }
    }
}
