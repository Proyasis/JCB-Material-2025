using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Resources;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Resources;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Pros.RSM.Business.Services
{
    public class SiteService : ISiteService
    {
        private RSMContext dbContext;

        public SiteService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public SiteModel CreateSite(SiteModel model)
        {
            var SiteCheck = dbContext.Site.Where(row => row.CustomerKeyNavigation.CompanyKey == DbConstants.User.CompanyKey && row.SiteName.ToLower() == model.SiteName.ToLower() && row.CustomerKey == model.CustomerKey).ToList();
            Site Site = new Site();


            //FillSiteTypes(model);

            if (SiteCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorSiteExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Int64 maxKey = dbContext.Site.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    Site.RowKey = maxKey + 1;
                    Site.SiteName = model.SiteName;
                    Site.SiteAddress = model.SiteAddress;
                    Site.CustomerKey = model.CustomerKey;
                    Site.IsActive = model.IsActive;
                    // Site.CreatedBy = 1; // TO DO - This value should be from model
                    // Site.CreatedDate = DateTime.UtcNow; // TO DO - UtcNow is correct nor not??
                    dbContext.Site.Add(Site);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = Site.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Site, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveSite;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Site, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public SiteModel UpdateSite(SiteModel model)
        {

            //FillSiteTypes(model);

            var SiteCheck = dbContext.Site.Where(row => row.SiteName.ToLower() == model.SiteName.ToLower() && row.CustomerKey == model.CustomerKey && row.RowKey != model.RowKey).ToList();
            Site Site = new Site();

            if (SiteCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorSiteExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Site = dbContext.Site.SingleOrDefault(row => row.RowKey == model.RowKey);
                    Site.SiteName = model.SiteName;
                    Site.SiteAddress = model.SiteAddress;
                    Site.CustomerKey = model.CustomerKey;
                    Site.IsActive = model.IsActive;
                    //Site.ModifiedBy = 1; // TO DO - This value should be from model
                    // Site.ModifiedDate = DateTime.UtcNow; // TO DO - UtcNow is correct nor not??

                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Site, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveSite;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Site, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public List<SiteModel> GetAllSite(SiteModel model)
        {
            try
            {
                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;

                IQueryable<SiteModel> lstSite = dbContext.Site.Where(row => row.CustomerKeyNavigation.CompanyKey == DbConstants.User.CompanyKey && (row.SiteName.Contains(model.SiteName ?? "") || row.CustomerKeyNavigation.CustomerName.Contains(model.SiteName ?? "")))
                        .Select(row => new SiteModel
                        {
                            RowKey = row.RowKey,
                            SiteName = row.SiteName,
                            SiteAddress = row.SiteAddress,
                            CustomerKey = row.CustomerKey,
                            IsActive = row.IsActive,
                            CustomerName = row.CustomerKeyNavigation.CustomerName
                        });
                if (model.CustomerKey != 0)
                {
                    lstSite = lstSite.Where(row => row.CustomerKey == model.CustomerKey);
                }
                if (model.SortBy != null)
                {
                    SortSites(lstSite, model.SortBy, model.SortOrder);
                }
                model.TotalRecords = lstSite.Count();
                return lstSite.Skip(Skip).Take(Take).ToList();

            }
            catch (Exception ex)
            {
                model.Message = ex.Message;
                return new List<SiteModel>();
            }
        }
        private IQueryable<SiteModel> SortSites(IQueryable<SiteModel> Query, string SortName, string SortOrder)
        {

            string command = SortOrder == "desc" ? "OrderByDescending" : "OrderBy";
            var type = typeof(SiteModel);
            var property = type.GetProperty(SortName);
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);
            var resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { type, property.PropertyType },
                                          Query.Expression, Expression.Quote(orderByExpression));
            return Query.Provider.CreateQuery<SiteModel>(resultExpression);

        }


        public List<SiteModel> GetSelectedSites(Int32 customerKey)
        {
            try
            {
                var lstSite = dbContext.Site.Where(r => r.CustomerKey == customerKey)
                        .Select(row => new SiteModel
                        {
                            RowKey = row.RowKey,
                            SiteName = row.SiteName,
                            SiteAddress = row.SiteAddress,
                            CustomerKey = row.CustomerKey,
                            IsActive = row.IsActive,
                            CustomerName = row.CustomerKeyNavigation.CustomerName
                        }).ToList();

                return lstSite;
            }
            catch (Exception ex)
            {
                return new List<SiteModel>();
            }
        }



        public SiteModel GetSiteById(int? id)
        {
            try
            {

                SiteModel model = new SiteModel();


                model = dbContext.Site.Select(row => new SiteModel
                {

                    RowKey = row.RowKey,
                    SiteName = row.SiteName,
                    SiteAddress = row.SiteAddress,
                    CustomerKey = row.CustomerKey,
                    IsActive = row.IsActive,

                }).Where(x => x.RowKey == id).FirstOrDefault();

                if (model == null)
                {
                    model = new SiteModel();

                }

                return model;
            }
            catch (Exception ex)

            {
                // ActivityLog.CreateActivityLog(MenuConstants.Site, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new SiteModel();

            }
        }

        public SiteModel DeleteSite(SiteModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Site SiteModel = dbContext.Site.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.Site.Remove(SiteModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.Site, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteSite;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.Site, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteSite;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.Site, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public SiteModel CheckSiteNameExists(SiteModel model)
        {
            if (dbContext.Site.Where(x => x.SiteName.ToLower() == model.SiteName.ToLower() && x.CustomerKey == model.CustomerKey && x.RowKey != model.RowKey && x.CustomerKeyNavigation.CompanyKey == DbConstants.User.CompanyKey).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorSiteNameExists;
            }
            else
            {
                model.IsSuccessful = true;
                model.Message = "";
            }
            return model;
        }




    }
}
