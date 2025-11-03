using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Pros.RSM.Data.DBContext
{
    public partial class RSMContext : DbContext
    {
        public RSMContext()
        {
        }

        public RSMContext(DbContextOptions<RSMContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Action> Action { get; set; }
        public virtual DbSet<ActivityLog> ActivityLog { get; set; }
        public virtual DbSet<Audit> Audit { get; set; }
        public virtual DbSet<AutoNumberConfig> AutoNumberConfig { get; set; }
        public virtual DbSet<AutoNumberType> AutoNumberType { get; set; }
        public virtual DbSet<BloodGroup> BloodGroup { get; set; }
        public virtual DbSet<City> City { get; set; }
        public virtual DbSet<Company> Company { get; set; }
        public virtual DbSet<CompanyMenu> CompanyMenu { get; set; }
        public virtual DbSet<Customer> Customer { get; set; }
        public virtual DbSet<CustomerOpening> CustomerOpening { get; set; }
        public virtual DbSet<CustomerPayment> CustomerPayment { get; set; }
        public virtual DbSet<CustomerReceipt> CustomerReceipt { get; set; }
        public virtual DbSet<CustomerRepayment> CustomerRepayment { get; set; }
        public virtual DbSet<CustomerType> CustomerType { get; set; }
        public virtual DbSet<DailyCollection> DailyCollection { get; set; }
        public virtual DbSet<DailyCollectionDetail> DailyCollectionDetail { get; set; }
        public virtual DbSet<DailyCollectionExpense> DailyCollectionExpense { get; set; }
        public virtual DbSet<DailyCollectionPayment> DailyCollectionPayment { get; set; }
        public virtual DbSet<Designation> Designation { get; set; }
        public virtual DbSet<DesignationPermission> DesignationPermission { get; set; }
        public virtual DbSet<Expense> Expense { get; set; }
        public virtual DbSet<ExpenseType> ExpenseType { get; set; }
        public virtual DbSet<Gstmaster> Gstmaster { get; set; }
        public virtual DbSet<InvoiceDetail> InvoiceDetail { get; set; }
        public virtual DbSet<InvoiceMaster> InvoiceMaster { get; set; }
        public virtual DbSet<Login> Login { get; set; }
        public virtual DbSet<Menu> Menu { get; set; }
        public virtual DbSet<MenuAccess> MenuAccess { get; set; }
        public virtual DbSet<MenuAction> MenuAction { get; set; }
        public virtual DbSet<MenuType> MenuType { get; set; }
        public virtual DbSet<OpeningPayment> OpeningPayment { get; set; }
        public virtual DbSet<OpeningReceipt> OpeningReceipt { get; set; }
        public virtual DbSet<OtherAmountType> OtherAmountType { get; set; }
        public virtual DbSet<OtherCharge> OtherCharge { get; set; }
        public virtual DbSet<PrintConfiguration> PrintConfiguration { get; set; }
        public virtual DbSet<PrintPaperSizes> PrintPaperSizes { get; set; }
        public virtual DbSet<PrintSizeConvertionChart> PrintSizeConvertionChart { get; set; }
        public virtual DbSet<PurchaseInvoice> PurchaseInvoice { get; set; }
        public virtual DbSet<PurchaseInvoiceDetail> PurchaseInvoiceDetail { get; set; }
        public virtual DbSet<PurchaseInvoicePayment> PurchaseInvoicePayment { get; set; }
        public virtual DbSet<RentType> RentType { get; set; }
        public virtual DbSet<Role> Role { get; set; }
        public virtual DbSet<SalaryPayment> SalaryPayment { get; set; }
        public virtual DbSet<Site> Site { get; set; }
        public virtual DbSet<StaffAdvance> StaffAdvance { get; set; }
        public virtual DbSet<StaffBattaPayment> StaffBattaPayment { get; set; }
        public virtual DbSet<StaffDetails> StaffDetails { get; set; }
        public virtual DbSet<StaffDetailsWage> StaffDetailsWage { get; set; }
        public virtual DbSet<StaffOpening> StaffOpening { get; set; }
        public virtual DbSet<StaffPayment> StaffPayment { get; set; }
        public virtual DbSet<StaffReceipt> StaffReceipt { get; set; }
        public virtual DbSet<StaffReimbursement> StaffReimbursement { get; set; }
        public virtual DbSet<StaffRepayment> StaffRepayment { get; set; }
        public virtual DbSet<StaffSalary> StaffSalary { get; set; }
        public virtual DbSet<StaffSalaryOther> StaffSalaryOther { get; set; }
        public virtual DbSet<StaffWageDetail> StaffWageDetail { get; set; }
        public virtual DbSet<State> State { get; set; }
        public virtual DbSet<Status> Status { get; set; }
   
        public virtual DbSet<Supplier> Supplier { get; set; }
        public virtual DbSet<SupplierOpening> SupplierOpening { get; set; }
        public virtual DbSet<SupplierPayment> SupplierPayment { get; set; }
        public virtual DbSet<SupplierRepayment> SupplierRepayment { get; set; }
        public virtual DbSet<SupplierType> SupplierType { get; set; }
        public virtual DbSet<Trip> Trip { get; set; }
        public virtual DbSet<Material> Material { get; set; }


        public virtual DbSet<TripOtherCharge> TripOtherCharge { get; set; }
        public virtual DbSet<TripReceipt> TripReceipt { get; set; }
        public virtual DbSet<TripStatus> TripStatus { get; set; }
        public virtual DbSet<UnitOfMeasure> UnitOfMeasure { get; set; }
        public virtual DbSet<UserPermission> UserPermission { get; set; }
        public virtual DbSet<Vehicle> Vehicle { get; set; }
        public virtual DbSet<VehicleRent> VehicleRent { get; set; }
        public virtual DbSet<VehicleRentDetail> VehicleRentDetail { get; set; }
        public virtual DbSet<VehicleType> VehicleType { get; set; }
        public virtual DbSet<WageType> WageType { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer(@"Server=AZARUDEEN\SQL2022;Initial Catalog=DB_A64CDE_jcbUser;MultipleActiveResultSets=true;User ID=sa;Password=star");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "2.2.0-rtm-35687");

            modelBuilder.Entity<Action>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.ActionCode)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.ActionName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.DateAdded).HasColumnType("datetime");

                entity.Property(e => e.DateModified).HasColumnType("datetime");
            });

            modelBuilder.Entity<ActivityLog>(entity =>
            {
                entity.Property(e => e.ActionCode)
                    .HasMaxLength(5)
                    .IsUnicode(false);

                entity.Property(e => e.Date).HasColumnType("datetime");

                entity.Property(e => e.Exception)
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.HostName).HasMaxLength(50);

                entity.Property(e => e.Level)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Logger)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.MenuCode)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Message)
                    .IsRequired()
                    .HasMaxLength(4000)
                    .IsUnicode(false);

                entity.Property(e => e.RowKey).HasMaxLength(50);

                entity.Property(e => e.Thread)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Audit>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.ActionName)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.ChangedValues)
                    .HasMaxLength(8000)
                    .IsUnicode(false);

                entity.Property(e => e.DateAdded).HasColumnType("datetime");

                entity.Property(e => e.PrimaryKey)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TableName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<AutoNumberConfig>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.PrefixText).HasMaxLength(10);

                entity.Property(e => e.SufixText).HasMaxLength(10);

                entity.HasOne(d => d.AutoNumberTypeKeyNavigation)
                    .WithMany(p => p.AutoNumberConfig)
                    .HasForeignKey(d => d.AutoNumberTypeKey)
                    .HasConstraintName("FK_AutoNumberConfig_AutoNumberType");
            });

            modelBuilder.Entity<AutoNumberType>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.AutoNumberName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<BloodGroup>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.BloodGroupName)
                    .IsRequired()
                    .HasMaxLength(5);

                entity.Property(e => e.BloodGroupNameLocal).HasMaxLength(5);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<City>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CityCode)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.CityName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.StateKeyNavigation)
                    .WithMany(p => p.City)
                    .HasForeignKey(d => d.StateKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_City_State");
            });

            modelBuilder.Entity<Company>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.ActivationKey).HasMaxLength(50);

                entity.Property(e => e.Address).HasMaxLength(500);

                entity.Property(e => e.BaseWorkingDays).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CompanyLogo).HasMaxLength(50);

                entity.Property(e => e.CompanyName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.EmailId).HasMaxLength(100);

                entity.Property(e => e.Gstinnumber)
                    .HasColumnName("GSTINNumber")
                    .HasMaxLength(50);

                entity.Property(e => e.OpeningBalance).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.PhoneNumber1).HasMaxLength(50);

                entity.Property(e => e.PhoneNumber2).HasMaxLength(1000);

                entity.Property(e => e.WebSite).HasMaxLength(50);

                entity.HasOne(d => d.StateKeyNavigation)
                    .WithMany(p => p.Company)
                    .HasForeignKey(d => d.StateKey)
                    .HasConstraintName("FK_Company_State");
            });

            modelBuilder.Entity<CompanyMenu>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.DateAdded).HasColumnType("datetime");

                entity.Property(e => e.DateModified).HasColumnType("datetime");

                entity.HasOne(d => d.CompanyKeyNavigation)
                    .WithMany(p => p.CompanyMenu)
                    .HasForeignKey(d => d.CompanyKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CompanyMenu_Company");

                entity.HasOne(d => d.MenuKeyNavigation)
                    .WithMany(p => p.CompanyMenu)
                    .HasForeignKey(d => d.MenuKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CompanyMenu_Menu");
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.ContactAddress).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CustomerName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Gstinnumber)
                    .HasColumnName("GSTINNumber")
                    .HasMaxLength(50);

                entity.Property(e => e.MobileNumber).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpeningBalance).HasColumnType("decimal(18, 3)");

                entity.HasOne(d => d.CustomerTypeKeyNavigation)
                    .WithMany(p => p.Customer)
                    .HasForeignKey(d => d.CustomerTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Customer_CustomerType");

                entity.HasOne(d => d.StateKeyNavigation)
                    .WithMany(p => p.Customer)
                    .HasForeignKey(d => d.StateKey)
                    .HasConstraintName("FK_Customer_State");
            });

            modelBuilder.Entity<CustomerOpening>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpeningBalance).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.OpeningDate).HasColumnType("datetime");

                entity.HasOne(d => d.CustomerKeyNavigation)
                    .WithMany(p => p.CustomerOpening)
                    .HasForeignKey(d => d.CustomerKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CustomerOpening_Customer");
            });

            modelBuilder.Entity<CustomerPayment>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.CustomerKeyNavigation)
                    .WithMany(p => p.CustomerPayment)
                    .HasForeignKey(d => d.CustomerKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CustomerPayment_Customer");
            });

            modelBuilder.Entity<CustomerReceipt>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.AdvanceAdjusted).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.AdvanceAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.AmountReceived).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.BalanceAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CustomerOldBalance).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.DueAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ReceiptDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.CustomerKeyNavigation)
                    .WithMany(p => p.CustomerReceipt)
                    .HasForeignKey(d => d.CustomerKey)
                    .HasConstraintName("FK_CustomerReceipt_Customer");
            });

            modelBuilder.Entity<CustomerRepayment>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.AdvanceKeyNavigation)
                    .WithMany(p => p.CustomerRepaymentAdvanceKeyNavigation)
                    .HasForeignKey(d => d.AdvanceKey)
                    .HasConstraintName("FK_CustomerRepayment_CustomerReceipt1");

                entity.HasOne(d => d.CustomerPaymentKeyNavigation)
                    .WithMany(p => p.CustomerRepayment)
                    .HasForeignKey(d => d.CustomerPaymentKey)
                    .HasConstraintName("FK_CustomerRepayment_CustomerPayment");

                entity.HasOne(d => d.ReceiptKeyNavigation)
                    .WithMany(p => p.CustomerRepaymentReceiptKeyNavigation)
                    .HasForeignKey(d => d.ReceiptKey)
                    .HasConstraintName("FK_CustomerRepayment_CustomerReceipt");
            });

            modelBuilder.Entity<CustomerType>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CustomerTypeName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<DailyCollection>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.CollectionDate).HasColumnType("datetime");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ExpenseAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.StaffKeyNavigation)
                    .WithMany(p => p.DailyCollection)
                    .HasForeignKey(d => d.StaffKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DailyCollection_StaffDetails");
            });

            modelBuilder.Entity<DailyCollectionDetail>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.AmountReceived).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 3)");

                entity.HasOne(d => d.DailyCollectionKeyNavigation)
                    .WithMany(p => p.DailyCollectionDetail)
                    .HasForeignKey(d => d.DailyCollectionKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DailyCollectionDetail_DailyCollection");

                entity.HasOne(d => d.ReceiptKeyNavigation)
                    .WithMany(p => p.DailyCollectionDetail)
                    .HasForeignKey(d => d.ReceiptKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DailyCollectionDetail_CustomerReceipt");
            });

            modelBuilder.Entity<DailyCollectionExpense>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.DailyCollectionKeyNavigation)
                    .WithMany(p => p.DailyCollectionExpense)
                    .HasForeignKey(d => d.DailyCollectionKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DailyCollectionExpense_DailyCollection");

                entity.HasOne(d => d.ExpenseKeyNavigation)
                    .WithMany(p => p.DailyCollectionExpense)
                    .HasForeignKey(d => d.ExpenseKey)
                    .HasConstraintName("FK_DailyCollectionExpense_Expense");
            });

            modelBuilder.Entity<DailyCollectionPayment>(entity =>
            {
                entity.HasKey(e => e.RowKey)
                    .HasName("PK_DailCollectionPayment");

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.DailyCollectionKeyNavigation)
                    .WithMany(p => p.DailyCollectionPayment)
                    .HasForeignKey(d => d.DailyCollectionKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DailCollectionPayment_DailyCollection");

                entity.HasOne(d => d.SupplierPaymentKeyNavigation)
                    .WithMany(p => p.DailyCollectionPayment)
                    .HasForeignKey(d => d.SupplierPaymentKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DailCollectionPayment_SupplierPayment");
            });

            modelBuilder.Entity<Designation>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DesignationName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            });

            modelBuilder.Entity<DesignationPermission>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.ActionKeyNavigation)
                    .WithMany(p => p.DesignationPermission)
                    .HasForeignKey(d => d.ActionKey)
                    .HasConstraintName("FK_DesignationPermission_Action");

                entity.HasOne(d => d.DesignationKeyNavigation)
                    .WithMany(p => p.DesignationPermission)
                    .HasForeignKey(d => d.DesignationKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DesignationPermission_Designation");

                entity.HasOne(d => d.MenuKeyNavigation)
                    .WithMany(p => p.DesignationPermission)
                    .HasForeignKey(d => d.MenuKey)
                    .HasConstraintName("FK_DesignationPermission_Menu");
            });

            modelBuilder.Entity<Expense>(entity =>
            {
                entity.HasKey(e => e.RowKey)
                    .HasName("PK_Expense_1");

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ExpenseDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(500);

                entity.HasOne(d => d.ExpenseTypeKeyNavigation)
                    .WithMany(p => p.Expense)
                    .HasForeignKey(d => d.ExpenseTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Expense_ExpenseType");

                entity.HasOne(d => d.SpentByStaffKeyNavigation)
                    .WithMany(p => p.Expense)
                    .HasForeignKey(d => d.SpentByStaffKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Expense_StaffDetails");

                entity.HasOne(d => d.TripKeyNavigation)
                    .WithMany(p => p.Expense)
                    .HasForeignKey(d => d.TripKey)
                    .HasConstraintName("FK_Expense_Trip");

                entity.HasOne(d => d.VehicleKeyNavigation)
                    .WithMany(p => p.Expense)
                    .HasForeignKey(d => d.VehicleKey)
                    .HasConstraintName("FK_Expense_Vehicle");
            });

            modelBuilder.Entity<ExpenseType>(entity =>
            {
                entity.HasKey(e => e.RowKey)
                    .HasName("PK__ExpenseT__5008C76007F6335A");

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ExpenseTypeName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.GstmasterKey).HasColumnName("GSTMasterKey");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.GstmasterKeyNavigation)
                    .WithMany(p => p.ExpenseType)
                    .HasForeignKey(d => d.GstmasterKey)
                    .HasConstraintName("FK_ExpenseType_GSTMaster");
            });

            modelBuilder.Entity<Gstmaster>(entity =>
            {
                entity.HasKey(e => e.RowKey)
                    .HasName("PK_GSTMaster_1");

                entity.ToTable("GSTMaster");

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CessPer).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Cgstper)
                    .HasColumnName("CGSTPer")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Hsnsaccode)
                    .IsRequired()
                    .HasColumnName("HSNSACCode")
                    .HasMaxLength(10);

                entity.Property(e => e.Igstper)
                    .HasColumnName("IGSTPer")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Sgstper)
                    .HasColumnName("SGSTPer")
                    .HasColumnType("decimal(18, 2)");
            });

            modelBuilder.Entity<InvoiceDetail>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.InvoiceKeyNavigation)
                    .WithMany(p => p.InvoiceDetail)
                    .HasForeignKey(d => d.InvoiceKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_InvoiceDetail_InvoiceMaster");

                entity.HasOne(d => d.TripKeyNavigation)
                    .WithMany(p => p.InvoiceDetail)
                    .HasForeignKey(d => d.TripKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_InvoiceDetail_Trip");
            });

            modelBuilder.Entity<InvoiceMaster>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.InvoiceDate).HasColumnType("datetime");

                entity.Property(e => e.InvoiceNumber)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.CustomerKeyNavigation)
                    .WithMany(p => p.InvoiceMaster)
                    .HasForeignKey(d => d.CustomerKey)
                    .HasConstraintName("FK_InvoiceMaster_Customer");
            });

            modelBuilder.Entity<Login>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.AppUserName).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EmailId).HasMaxLength(100);

                entity.Property(e => e.LoginId)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(300);

                entity.Property(e => e.PhoneNo).HasMaxLength(30);

                entity.HasOne(d => d.CompanyKeyNavigation)
                    .WithMany(p => p.Login)
                    .HasForeignKey(d => d.CompanyKey)
                    .HasConstraintName("FK_Login_Company");

                entity.HasOne(d => d.RoleKeyNavigation)
                    .WithMany(p => p.Login)
                    .HasForeignKey(d => d.RoleKey)
                    .HasConstraintName("FK_Login_Role");

                entity.HasOne(d => d.StaffDetailsKeyNavigation)
                    .WithMany(p => p.Login)
                    .HasForeignKey(d => d.StaffDetailsKey)
                    .HasConstraintName("FK_Login_StaffDetails");
            });

            modelBuilder.Entity<Menu>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.ActionName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.ControllerName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.DateAdded).HasColumnType("datetime");

                entity.Property(e => e.DateModified).HasColumnType("datetime");

                entity.Property(e => e.IconClassName).HasMaxLength(50);

                entity.Property(e => e.MenuCode)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.MenuName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.OptionalParameter).HasMaxLength(50);

                entity.HasOne(d => d.MenuTypeKeyNavigation)
                    .WithMany(p => p.Menu)
                    .HasForeignKey(d => d.MenuTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Menu_MenuType");
            });

            modelBuilder.Entity<MenuAccess>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.HasIndex(e => new { e.MenuId, e.StaffDetailsKey })
                    .HasName("IX_MenuAccess")
                    .IsUnique();

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Menu)
                    .WithMany(p => p.MenuAccess)
                    .HasForeignKey(d => d.MenuId)
                    .HasConstraintName("FK_MenuAccess_Menu");

                entity.HasOne(d => d.StaffDetailsKeyNavigation)
                    .WithMany(p => p.MenuAccess)
                    .HasForeignKey(d => d.StaffDetailsKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MenuAccess_MenuAccess");
            });

            modelBuilder.Entity<MenuAction>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.DateAdded).HasColumnType("datetime");

                entity.Property(e => e.DateModified).HasColumnType("datetime");

                entity.HasOne(d => d.ActionKeyNavigation)
                    .WithMany(p => p.MenuAction)
                    .HasForeignKey(d => d.ActionKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MenuAction_Action");

                entity.HasOne(d => d.MenuKeyNavigation)
                    .WithMany(p => p.MenuAction)
                    .HasForeignKey(d => d.MenuKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MenuAction_Menu");
            });

            modelBuilder.Entity<MenuType>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.DateAdded).HasColumnType("datetime");

                entity.Property(e => e.DateModified).HasColumnType("datetime");

                entity.Property(e => e.IconClassName).HasMaxLength(50);

                entity.Property(e => e.MenuTypeName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<OpeningPayment>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Discount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.PaymentKeyNavigation)
                    .WithMany(p => p.OpeningPayment)
                    .HasForeignKey(d => d.PaymentKey)
                    .HasConstraintName("FK_OpeningPayment_StaffPayment");

                entity.HasOne(d => d.SupplierOpeningKeyNavigation)
                    .WithMany(p => p.OpeningPayment)
                    .HasForeignKey(d => d.SupplierOpeningKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_OpeningPayment_SupplierOpening");
            });

            modelBuilder.Entity<OpeningReceipt>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Discount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ReceiptDate).HasColumnType("datetime");

                entity.Property(e => e.ReceivedAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.CustomerOpeningKeyNavigation)
                    .WithMany(p => p.OpeningReceipt)
                    .HasForeignKey(d => d.CustomerOpeningKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_OpeningReceipt_CustomerOpening");

                entity.HasOne(d => d.ReceiptKeyNavigation)
                    .WithMany(p => p.OpeningReceipt)
                    .HasForeignKey(d => d.ReceiptKey)
                    .HasConstraintName("FK_OpeningReceipt_CustomerReceipt");
            });

            modelBuilder.Entity<OtherAmountType>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtherAmountTypeName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<OtherCharge>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OtherChargeName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<PrintConfiguration>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.PrintTypeName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.PaperSizeKeyNavigation)
                    .WithMany(p => p.PrintConfiguration)
                    .HasForeignKey(d => d.PaperSizeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PrintPaperSizes");
            });

            modelBuilder.Entity<PrintPaperSizes>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.PaperSize)
                    .IsRequired()
                    .HasMaxLength(5);
            });

            modelBuilder.Entity<PrintSizeConvertionChart>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.HasIndex(e => new { e.FromSizeKey, e.ToSizeKey })
                    .HasName("IX_PrintSizeConvertionChart")
                    .IsUnique();

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.Size).HasColumnType("decimal(6, 2)");

                entity.HasOne(d => d.FromSizeKeyNavigation)
                    .WithMany(p => p.PrintSizeConvertionChartFromSizeKeyNavigation)
                    .HasForeignKey(d => d.FromSizeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PrintSizeConvertionChart_PrintPaperSizes");

                entity.HasOne(d => d.ToSizeKeyNavigation)
                    .WithMany(p => p.PrintSizeConvertionChartToSizeKeyNavigation)
                    .HasForeignKey(d => d.ToSizeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PrintSizeConvertionChart_PrintPaperSizes1");
            });

            modelBuilder.Entity<PurchaseInvoice>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Discount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.DueAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.InvoiceDate).HasColumnType("datetime");

                entity.Property(e => e.InvoiceNumber).HasMaxLength(50);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OneTimeSupplierAddress).HasMaxLength(500);

                entity.Property(e => e.OneTimeSupplierGstinnumber)
                    .HasColumnName("OneTimeSupplierGSTINNumber")
                    .HasMaxLength(50);

                entity.Property(e => e.OneTimeSupplierName).HasMaxLength(50);

                entity.Property(e => e.OneTimeSupplierPhone).HasMaxLength(20);

                entity.Property(e => e.Remarks).HasMaxLength(250);

                entity.Property(e => e.RoundOff).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.VoucherNumber)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.PaymentKeyNavigation)
                    .WithMany(p => p.PurchaseInvoice)
                    .HasForeignKey(d => d.PaymentKey)
                    .HasConstraintName("FK_PurchaseInvoice_SupplierPayment");

                entity.HasOne(d => d.SupplierKeyNavigation)
                    .WithMany(p => p.PurchaseInvoice)
                    .HasForeignKey(d => d.SupplierKey)
                    .HasConstraintName("FK_PurchaseInvoice_Supplier");

                entity.HasOne(d => d.SupplierTypeKeyNavigation)
                    .WithMany(p => p.PurchaseInvoice)
                    .HasForeignKey(d => d.SupplierTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PurchaseInvoice_CustomerType");
            });

            modelBuilder.Entity<PurchaseInvoiceDetail>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.AmountWithGst)
                    .HasColumnName("AmountWithGST")
                    .HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Cgstamount)
                    .HasColumnName("CGSTAmount")
                    .HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Cgstper)
                    .HasColumnName("CGSTPer")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Igstamount)
                    .HasColumnName("IGSTAmount")
                    .HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Igstper)
                    .HasColumnName("IGSTPer")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PurchasedUnit).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Rate).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.RateWithGst)
                    .HasColumnName("RateWithGST")
                    .HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Remarks).HasMaxLength(250);

                entity.Property(e => e.Sgstamount)
                    .HasColumnName("SGSTAmount")
                    .HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Sgstper)
                    .HasColumnName("SGSTPer")
                    .HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.ExpenseTypeKeyNavigation)
                    .WithMany(p => p.PurchaseInvoiceDetail)
                    .HasForeignKey(d => d.ExpenseTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PurchaseInvoiceDetail_ExpenseType");

                entity.HasOne(d => d.PurchaseInvoiceKeyNavigation)
                    .WithMany(p => p.PurchaseInvoiceDetail)
                    .HasForeignKey(d => d.PurchaseInvoiceKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PurchaseInvoiceDetail_PurchaseInvoice");

                entity.HasOne(d => d.VehicleKeyNavigation)
                    .WithMany(p => p.PurchaseInvoiceDetail)
                    .HasForeignKey(d => d.VehicleKey)
                    .HasConstraintName("FK_PurchaseInvoiceDetail_Vehicle");
            });

            modelBuilder.Entity<PurchaseInvoicePayment>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Discount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.PurchaseInvoiceKeyNavigation)
                    .WithMany(p => p.PurchaseInvoicePayment)
                    .HasForeignKey(d => d.PurchaseInvoiceKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PurchaseInvoicePayment_PurchaseInvoice");

                entity.HasOne(d => d.SupplierPaymentKeyNavigation)
                    .WithMany(p => p.PurchaseInvoicePayment)
                    .HasForeignKey(d => d.SupplierPaymentKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PurchaseInvoicePayment_SupplierPayment");
            });

            modelBuilder.Entity<RentType>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.RentTypeCode)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.RentTypeName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.RowKey)
                    .HasName("PK__Role__5008C76003317E3D");

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.RoleName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<SalaryPayment>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.StaffPaymentKeyNavigation)
                    .WithMany(p => p.SalaryPayment)
                    .HasForeignKey(d => d.StaffPaymentKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_SalaryPayment_StaffPayment");

                entity.HasOne(d => d.StaffSalaryKeyNavigation)
                    .WithMany(p => p.SalaryPayment)
                    .HasForeignKey(d => d.StaffSalaryKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_SalaryPayment_StaffSalary");
            });

            modelBuilder.Entity<Site>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SiteAddress).HasMaxLength(500);

                entity.Property(e => e.SiteName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.CustomerKeyNavigation)
                    .WithMany(p => p.Site)
                    .HasForeignKey(d => d.CustomerKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Site_Customer");
            });

            modelBuilder.Entity<StaffAdvance>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.AdvanceAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.StaffKeyNavigation)
                    .WithMany(p => p.StaffAdvance)
                    .HasForeignKey(d => d.StaffKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffAdvance_StaffDetails");
            });

            modelBuilder.Entity<StaffBattaPayment>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.ReceiptKeyNavigation)
                    .WithMany(p => p.StaffBattaPayment)
                    .HasForeignKey(d => d.ReceiptKey)
                    .HasConstraintName("FK_StaffBattaPayment_CustomerReceipt");

                entity.HasOne(d => d.StaffKeyNavigation)
                    .WithMany(p => p.StaffBattaPayment)
                    .HasForeignKey(d => d.StaffKey)
                    .HasConstraintName("FK_StaffBattaPayment_StaffDetails");

                entity.HasOne(d => d.StaffPaymentKeyNavigation)
                    .WithMany(p => p.StaffBattaPayment)
                    .HasForeignKey(d => d.StaffPaymentKey)
                    .HasConstraintName("FK_StaffBattaPayment_StaffPayment");

                entity.HasOne(d => d.StaffSalaryKeyNavigation)
                    .WithMany(p => p.StaffBattaPayment)
                    .HasForeignKey(d => d.StaffSalaryKey)
                    .HasConstraintName("FK_StaffBattaPayment_StaffSalary");

                entity.HasOne(d => d.TripKeyNavigation)
                    .WithMany(p => p.StaffBattaPayment)
                    .HasForeignKey(d => d.TripKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffBattaPayment_Trip");
            });

            modelBuilder.Entity<StaffDetails>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EmailId).HasMaxLength(100);

                entity.Property(e => e.LoginId).HasMaxLength(15);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpeningBalance).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Password).HasMaxLength(300);

                entity.Property(e => e.PermanentAddress).HasMaxLength(500);

                entity.Property(e => e.PhoneNo).HasMaxLength(30);

                entity.Property(e => e.PhoneNo2).HasMaxLength(30);

                entity.Property(e => e.PresentAddress).HasMaxLength(500);

                entity.Property(e => e.SalaryAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.StaffName).HasMaxLength(80);

                entity.HasOne(d => d.DesignationKeyNavigation)
                    .WithMany(p => p.StaffDetails)
                    .HasForeignKey(d => d.DesignationKey)
                    .HasConstraintName("FK_StaffDetails_Designation");

                entity.HasOne(d => d.WageTypeKeyNavigation)
                    .WithMany(p => p.StaffDetails)
                    .HasForeignKey(d => d.WageTypeKey)
                    .HasConstraintName("FK_StaffDetails_RentType");
            });

            modelBuilder.Entity<StaffDetailsWage>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.StaffKeyNavigation)
                    .WithMany(p => p.StaffDetailsWage)
                    .HasForeignKey(d => d.StaffKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffDetailsWage_StaffDetails");

                entity.HasOne(d => d.WageTypeKeyNavigation)
                    .WithMany(p => p.StaffDetailsWage)
                    .HasForeignKey(d => d.WageTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffDetailsWage_WageType");
            });

            modelBuilder.Entity<StaffOpening>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpeningBalance).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.OpeningDate).HasColumnType("datetime");

                entity.HasOne(d => d.StaffKeyNavigation)
                    .WithMany(p => p.StaffOpening)
                    .HasForeignKey(d => d.StaffKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffOpening_StaffDetails");
            });

            modelBuilder.Entity<StaffPayment>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.StaffKeyNavigation)
                    .WithMany(p => p.StaffPayment)
                    .HasForeignKey(d => d.StaffKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffPayment_StaffDetails");
            });

            modelBuilder.Entity<StaffReceipt>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.AmountReceived).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ReceiptDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.StaffKeyNavigation)
                    .WithMany(p => p.StaffReceipt)
                    .HasForeignKey(d => d.StaffKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffReceipt_StaffDetails");
            });

            modelBuilder.Entity<StaffReimbursement>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ReimburseAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ReimburseDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.ExpenseKeyNavigation)
                    .WithMany(p => p.StaffReimbursement)
                    .HasForeignKey(d => d.ExpenseKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffReimbursement_Expense");

                entity.HasOne(d => d.StaffPaymentKeyNavigation)
                    .WithMany(p => p.StaffReimbursement)
                    .HasForeignKey(d => d.StaffPaymentKey)
                    .HasConstraintName("FK_StaffReimbursement_StaffPayment");

                entity.HasOne(d => d.StaffSalaryKeyNavigation)
                    .WithMany(p => p.StaffReimbursement)
                    .HasForeignKey(d => d.StaffSalaryKey)
                    .HasConstraintName("FK_StaffReimbursement_StaffSalary");

                entity.HasOne(d => d.SupplierPaymentKeyNavigation)
                    .WithMany(p => p.StaffReimbursement)
                    .HasForeignKey(d => d.SupplierPaymentKey)
                    .HasConstraintName("FK_StaffReimbursement_SupplierPayment");
            });

            modelBuilder.Entity<StaffRepayment>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ReceiptDate).HasColumnType("datetime");

                entity.Property(e => e.ReceivedAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.StaffAdvanceKeyNavigation)
                    .WithMany(p => p.StaffRepayment)
                    .HasForeignKey(d => d.StaffAdvanceKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffRepayment_StaffAdvance");

                entity.HasOne(d => d.StaffReceiptKeyNavigation)
                    .WithMany(p => p.StaffRepayment)
                    .HasForeignKey(d => d.StaffReceiptKey)
                    .HasConstraintName("FK_StaffRepayment_StaffReceipt");

                entity.HasOne(d => d.StaffSalaryKeyNavigation)
                    .WithMany(p => p.StaffRepayment)
                    .HasForeignKey(d => d.StaffSalaryKey)
                    .HasConstraintName("FK_StaffRepayment_StaffSalary");
            });

            modelBuilder.Entity<StaffSalary>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.AdvanceDeducted).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.BattaPaid).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.FromDate).HasColumnType("datetime");

                entity.Property(e => e.LossOfPay).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.MonthlySalary).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.NetSalary).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.NoOfDaysWorked).HasColumnType("decimal(4, 2)");

                entity.Property(e => e.OverTimeAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.OverTimeHours).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.OverTimeRate).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.ReimubrsePaid).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Remarks).HasMaxLength(200);

                entity.Property(e => e.RoundOff).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.StaffOldAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.ToDate).HasColumnType("datetime");

                entity.Property(e => e.TotalSalary).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.TotalWorkingDays).HasColumnType("decimal(4, 2)");

                entity.HasOne(d => d.StaffKeyNavigation)
                    .WithMany(p => p.StaffSalary)
                    .HasForeignKey(d => d.StaffKey)
                    .HasConstraintName("FK_StaffSalary_StaffDetails");

                entity.HasOne(d => d.StaffPaymentKeyNavigation)
                    .WithMany(p => p.StaffSalary)
                    .HasForeignKey(d => d.StaffPaymentKey)
                    .HasConstraintName("FK_StaffSalary_StaffPayment");
            });

            modelBuilder.Entity<StaffSalaryOther>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.OtherAmountTypeKeyNavigation)
                    .WithMany(p => p.StaffSalaryOther)
                    .HasForeignKey(d => d.OtherAmountTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffSalaryOther_OtherAmountType");

                entity.HasOne(d => d.StaffSalaryKeyNavigation)
                    .WithMany(p => p.StaffSalaryOther)
                    .HasForeignKey(d => d.StaffSalaryKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffSalaryOther_StaffSalary");
            });

            modelBuilder.Entity<StaffWageDetail>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.BasicWage).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TotalWage).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.WageUnit).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.StaffSalaryKeyNavigation)
                    .WithMany(p => p.StaffWageDetail)
                    .HasForeignKey(d => d.StaffSalaryKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffWageDetail_StaffSalary");

                entity.HasOne(d => d.WageTypeKeyNavigation)
                    .WithMany(p => p.StaffWageDetail)
                    .HasForeignKey(d => d.WageTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_StaffWageDetail_WageType");
            });

            modelBuilder.Entity<State>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.StateCode).HasMaxLength(10);

                entity.Property(e => e.StateName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Status>(entity =>
            {
                entity.HasKey(e => e.RowKey)
                    .HasName("PK__Status__5008C7607F60ED59");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.StatusName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.ContactAddress).HasMaxLength(500);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Gstinnumber)
                    .HasColumnName("GSTINNumber")
                    .HasMaxLength(50);

                entity.Property(e => e.MobileNumber).HasMaxLength(100);

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpeningBalance).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.SupplierName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne(d => d.StateKeyNavigation)
                    .WithMany(p => p.Supplier)
                    .HasForeignKey(d => d.StateKey)
                    .HasConstraintName("FK_Supplier_State");
            });

            modelBuilder.Entity<SupplierOpening>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OpeningBalance).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.OpeningDate).HasColumnType("datetime");

                entity.HasOne(d => d.SupplierKeyNavigation)
                    .WithMany(p => p.SupplierOpening)
                    .HasForeignKey(d => d.SupplierKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_SupplierOpening_Supplier");
            });

            modelBuilder.Entity<SupplierPayment>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.AdvanceAdjusted).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.AdvanceAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.AmountPaid).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.BalanceAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.DueAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.SpentByStaffKeyNavigation)
                    .WithMany(p => p.SupplierPayment)
                    .HasForeignKey(d => d.SpentByStaffKey)
                    .HasConstraintName("FK_SupplierPayment_StaffDetails");

                entity.HasOne(d => d.SupplierKeyNavigation)
                    .WithMany(p => p.SupplierPayment)
                    .HasForeignKey(d => d.SupplierKey)
                    .HasConstraintName("FK_SupplierPayment_Supplier");
            });

            modelBuilder.Entity<SupplierRepayment>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PaymentDate).HasColumnType("datetime");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.AdvanceKeyNavigation)
                    .WithMany(p => p.SupplierRepaymentAdvanceKeyNavigation)
                    .HasForeignKey(d => d.AdvanceKey)
                    .HasConstraintName("FK_SupplierRepayment_SupplierPayment1");

                entity.HasOne(d => d.PaymentKeyNavigation)
                    .WithMany(p => p.SupplierRepaymentPaymentKeyNavigation)
                    .HasForeignKey(d => d.PaymentKey)
                    .HasConstraintName("FK_SupplierRepayment_SupplierPayment2");
            });

            modelBuilder.Entity<SupplierType>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.SupplierTypeName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Trip>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.AdditionalAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.CessAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.CessPer).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Cgstamount)
                    .HasColumnName("CGSTAmount")
                    .HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Cgstper)
                    .HasColumnName("CGSTPer")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CleanerBatta).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.CleanerBattaUnit).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.CustomerOldBalance).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Discount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.DriverBatta).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.DriverBattaUnit).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.DueAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.GstmasterKey).HasColumnName("GSTMasterKey");

                entity.Property(e => e.Igstamount)
                    .HasColumnName("IGSTAmount")
                    .HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Igstper)
                    .HasColumnName("IGSTPer")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.InvoiceDate).HasColumnType("datetime");

                entity.Property(e => e.InvoiceNumber).HasMaxLength(50);

                entity.Property(e => e.IsCleanerBattaClear).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsDriverBattaClear).HasDefaultValueSql("((0))");

                entity.Property(e => e.MeterEnd).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.MeterStart).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.OneTimeCustomerAddress).HasMaxLength(500);

                entity.Property(e => e.OneTimeCustomerGstinnumber)
                    .HasColumnName("OneTimeCustomerGSTINNumber")
                    .HasMaxLength(50);

                entity.Property(e => e.OneTimeCustomerName).HasMaxLength(100);

                entity.Property(e => e.OneTimeCustomerPhone).HasMaxLength(20);

                entity.Property(e => e.OneTimeCustomerSiteName).HasMaxLength(100);

                entity.Property(e => e.OtherCharges).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Remarks).HasMaxLength(250);

                entity.Property(e => e.RentAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.RentTotal).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.RentUnit).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.RentWithGst)
                    .HasColumnName("RentWithGST")
                    .HasColumnType("decimal(18, 3)");

                entity.Property(e => e.RentWithGsttotal)
                    .HasColumnName("RentWithGSTTotal")
                    .HasColumnType("decimal(18, 3)");

                entity.Property(e => e.RoundOff).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Sgstamount)
                    .HasColumnName("SGSTAmount")
                    .HasColumnType("decimal(18, 3)");

                entity.Property(e => e.Sgstper)
                    .HasColumnName("SGSTPer")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.StartDate).HasColumnType("datetime");

                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.TripDate).HasColumnType("datetime");

                entity.Property(e => e.TripEndDate).HasColumnType("datetime");

                entity.Property(e => e.TripNumber).HasMaxLength(50);

                entity.HasOne(d => d.CleanerKeyNavigation)
                    .WithMany(p => p.TripCleanerKeyNavigation)
                    .HasForeignKey(d => d.CleanerKey)
                    .HasConstraintName("FK_Trip_StaffDetails_Cleaner");

                entity.HasOne(d => d.CustomerKeyNavigation)
                    .WithMany(p => p.Trip)
                    .HasForeignKey(d => d.CustomerKey)
                    .HasConstraintName("FK_Trip_Customer");

                entity.HasOne(d => d.CustomerTypeKeyNavigation)
                    .WithMany(p => p.Trip)
                    .HasForeignKey(d => d.CustomerTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Trip_CustomerType");

                entity.HasOne(d => d.DriverKeyNavigation)
                    .WithMany(p => p.TripDriverKeyNavigation)
                    .HasForeignKey(d => d.DriverKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Trip_StaffDetails_Driver");

                entity.HasOne(d => d.GstmasterKeyNavigation)
                    .WithMany(p => p.Trip)
                    .HasForeignKey(d => d.GstmasterKey)
                    .HasConstraintName("FK_Trip_Trip");

                entity.HasOne(d => d.OneTimeCustomerStateKeyNavigation)
                    .WithMany(p => p.Trip)
                    .HasForeignKey(d => d.OneTimeCustomerStateKey)
                    .HasConstraintName("FK_Trip_State");

                entity.HasOne(d => d.ReceiptKeyNavigation)
                    .WithMany(p => p.Trip)
                    .HasForeignKey(d => d.ReceiptKey)
                    .HasConstraintName("FK_Trip_CustomerReceipt");

                entity.HasOne(d => d.RentTypeKeyNavigation)
                    .WithMany(p => p.Trip)
                    .HasForeignKey(d => d.RentTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Trip_RentType");

                entity.HasOne(d => d.SiteKeyNavigation)
                    .WithMany(p => p.Trip)
                    .HasForeignKey(d => d.SiteKey)
                    .HasConstraintName("FK_Trip_Site");

                entity.HasOne(d => d.TripStatusKeyNavigation)
                    .WithMany(p => p.Trip)
                    .HasForeignKey(d => d.TripStatusKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Trip_TripStatus");

                entity.HasOne(d => d.VehicleKeyNavigation)
                    .WithMany(p => p.Trip)
                    .HasForeignKey(d => d.VehicleKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Trip_Vehicle");
            });

            modelBuilder.Entity<TripOtherCharge>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.OtherChargeKeyNavigation)
                    .WithMany(p => p.TripOtherCharge)
                    .HasForeignKey(d => d.OtherChargeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TripOtherCharge_OtherCharge");

                entity.HasOne(d => d.TripKeyNavigation)
                    .WithMany(p => p.TripOtherCharge)
                    .HasForeignKey(d => d.TripKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TripOtherCharge_Trip");
            });

            modelBuilder.Entity<TripReceipt>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Discount).HasColumnType("decimal(18, 3)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.ReceiptDate).HasColumnType("datetime");

                entity.Property(e => e.ReceivedAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.HasOne(d => d.ReceiptKeyNavigation)
                    .WithMany(p => p.TripReceipt)
                    .HasForeignKey(d => d.ReceiptKey)
                    .HasConstraintName("FK_TripReceipt_CustomerReceipt");

                entity.HasOne(d => d.TripKeyNavigation)
                    .WithMany(p => p.TripReceipt)
                    .HasForeignKey(d => d.TripKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TripReceipt_Trip");
            });

            modelBuilder.Entity<TripStatus>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.TripStatusName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<UnitOfMeasure>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.Uomcode)
                    .IsRequired()
                    .HasColumnName("UOMCode")
                    .HasMaxLength(10);

                entity.Property(e => e.Uomgstcode)
                    .HasColumnName("UOMGSTCode")
                    .HasMaxLength(10);

                entity.Property(e => e.Uomgstname)
                    .HasColumnName("UOMGSTName")
                    .HasMaxLength(50);

                entity.Property(e => e.Uomname)
                    .IsRequired()
                    .HasColumnName("UOMName")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<UserPermission>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.ActionKeyNavigation)
                    .WithMany(p => p.UserPermission)
                    .HasForeignKey(d => d.ActionKey)
                    .HasConstraintName("FK_UserPermission_Action");

                entity.HasOne(d => d.MenuKeyNavigation)
                    .WithMany(p => p.UserPermission)
                    .HasForeignKey(d => d.MenuKey)
                    .HasConstraintName("FK_UserPermission_Menu");
            });

            modelBuilder.Entity<Vehicle>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.ChassisNumber).HasMaxLength(50);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EngineNumber).HasMaxLength(50);

                entity.Property(e => e.IncRentAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.InsuranceDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.PurchaseDate).HasColumnType("datetime");

                entity.Property(e => e.RegistrationNumber)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.RentAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.VehicleName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.RentTypeKeyNavigation)
                    .WithMany(p => p.Vehicle)
                    .HasForeignKey(d => d.RentTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Vehicle_RentType");

                entity.HasOne(d => d.VehicleTypeKeyNavigation)
                    .WithMany(p => p.Vehicle)
                    .HasForeignKey(d => d.VehicleTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Vehicle_VehicleType");
            });

            modelBuilder.Entity<VehicleRent>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.CustomerKeyNavigation)
                    .WithMany(p => p.VehicleRent)
                    .HasForeignKey(d => d.CustomerKey)
                    .HasConstraintName("FK_VehicleRent_Customer");

                entity.HasOne(d => d.VehicleKeyNavigation)
                    .WithMany(p => p.VehicleRent)
                    .HasForeignKey(d => d.VehicleKey)
                    .HasConstraintName("FK_VehicleRent_Vehicle");

                entity.HasOne(d => d.VehicleTypeKeyNavigation)
                    .WithMany(p => p.VehicleRent)
                    .HasForeignKey(d => d.VehicleTypeKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_VehicleRent_VehicleType");
            });

            modelBuilder.Entity<VehicleRentDetail>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.RowKey).ValueGeneratedNever();

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.EndRange).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.StartRange).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.VehicleRentKeyNavigation)
                    .WithMany(p => p.VehicleRentDetail)
                    .HasForeignKey(d => d.VehicleRentKey)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_VehicleRentDetail_VehicleRent");
            });

            modelBuilder.Entity<VehicleType>(entity =>
            {
                entity.HasKey(e => e.RowKey);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.GstmasterKey).HasColumnName("GSTMasterKey");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.VehicleTypeName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.GstmasterKeyNavigation)
                    .WithMany(p => p.VehicleType)
                    .HasForeignKey(d => d.GstmasterKey)
                    .HasConstraintName("FK_VehicleType_GSTMaster");
            });

            modelBuilder.Entity<WageType>(entity =>
            {
                entity.HasKey(e => e.RowKey)
                    .HasName("PK_WageTypeKey");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.Property(e => e.WageTypeCode).HasMaxLength(10);

                entity.Property(e => e.WageTypeName)
                    .IsRequired()
                    .HasMaxLength(50);
            });
        }
    }
}
