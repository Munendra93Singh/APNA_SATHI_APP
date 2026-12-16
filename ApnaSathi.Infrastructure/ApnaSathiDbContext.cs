using ApnaSathi.Domain;
using Microsoft.EntityFrameworkCore;

namespace ApnaSathi.Infrastructure;

public sealed class ApnaSathiDbContext : DbContext
{
    public ApnaSathiDbContext(DbContextOptions<ApnaSathiDbContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<State> States => Set<State>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<Village> Villages => Set<Village>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<UserPreferences> UserPreferences => Set<UserPreferences>();
    public DbSet<UserPreferenceRole> UserPreferenceRoles => Set<UserPreferenceRole>();
    public DbSet<FarmerProfile> FarmerProfiles => Set<FarmerProfile>();
    public DbSet<Crop> Crops => Set<Crop>();
    public DbSet<FarmerCrop> FarmerCrops => Set<FarmerCrop>();
    public DbSet<Mandi> Mandis => Set<Mandi>();
    public DbSet<MandiPrice> MandiPrices => Set<MandiPrice>();
    public DbSet<WeatherRecord> WeatherRecords => Set<WeatherRecord>();
    public DbSet<FarmingExpense> FarmingExpenses => Set<FarmingExpense>();
    public DbSet<FarmingSale> FarmingSales => Set<FarmingSale>();
    public DbSet<Employer> Employers => Set<Employer>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<LoanRepayment> LoanRepayments => Set<LoanRepayment>();
    public DbSet<GovernmentScheme> GovernmentSchemes => Set<GovernmentScheme>();
    public DbSet<SchemeDocument> SchemeDocuments => Set<SchemeDocument>();
    public DbSet<LocalServiceProvider> LocalServiceProviders => Set<LocalServiceProvider>();
    public DbSet<LocalService> LocalServices => Set<LocalService>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AIConversation> AIConversations => Set<AIConversation>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<LifeTask> LifeTasks => Set<LifeTask>();
    public DbSet<LifeReminder> LifeReminders => Set<LifeReminder>();
    public DbSet<UserMemory> UserMemories => Set<UserMemory>();
    public DbSet<FamilyGroup> FamilyGroups => Set<FamilyGroup>();
    public DbSet<FamilyMember> FamilyMembers => Set<FamilyMember>();
    public DbSet<FamilyInvitation> FamilyInvitations => Set<FamilyInvitation>();
    public DbSet<LifeDocument> LifeDocuments => Set<LifeDocument>();
    public DbSet<AIActionRequest> AIActionRequests => Set<AIActionRequest>();
    public DbSet<AIActionApproval> AIActionApprovals => Set<AIActionApproval>();
    public DbSet<LifeInsight> LifeInsights => Set<LifeInsight>();
    public DbSet<CropIssueReport> CropIssueReports => Set<CropIssueReport>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().Property(x => x.FullName).HasMaxLength(120);
        b.Entity<User>().Property(x => x.MobileNumber).HasMaxLength(10);
        b.Entity<User>().Property(x => x.Email).HasMaxLength(254);
        b.Entity<User>().Property(x => x.PasswordHash).HasMaxLength(512);
        b.Entity<Contact>().Property(x => x.FullName).HasMaxLength(120);
        b.Entity<Contact>().Property(x => x.MobileNumber).HasMaxLength(20);
        b.Entity<Contact>().Property(x => x.Email).HasMaxLength(254);
        b.Entity<Contact>().Property(x => x.Relationship).HasMaxLength(50);
        b.Entity<Contact>().Property(x => x.Notes).HasMaxLength(500);
        b.Entity<Contact>().HasIndex(x => new { x.UserId, x.MobileNumber });
        b.Entity<Contact>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Entity<Role>().Property(x => x.Name).HasMaxLength(32);
        b.Entity<RefreshToken>().Property(x => x.TokenHash).HasMaxLength(64);
        b.Entity<RefreshToken>().Property(x => x.ReplacedByTokenHash).HasMaxLength(64);
        b.Entity<Crop>().Property(x => x.Name).HasMaxLength(100);
        b.Entity<ExpenseCategory>().Property(x => x.Name).HasMaxLength(100);
        b.Entity<Job>().Property(x => x.Title).HasMaxLength(200);
        b.Entity<Job>().Property(x => x.Location).HasMaxLength(200);
        b.Entity<Job>().Property(x => x.JobType).HasMaxLength(32);
        b.Entity<Transaction>().Property(x => x.Type).HasMaxLength(32);
        b.Entity<Transaction>().Property(x => x.Description).HasMaxLength(500);
        b.Entity<GovernmentScheme>().Property(x => x.Name).HasMaxLength(200);
        b.Entity<GovernmentScheme>().Property(x => x.Category).HasMaxLength(100);
        b.Entity<GovernmentScheme>().Property(x => x.OfficialUrl).HasMaxLength(2048);
        b.Entity<LocalService>().Property(x => x.PinCode).HasMaxLength(6);

        b.Entity<User>().HasIndex(x => x.MobileNumber).IsUnique();
        b.Entity<User>().HasIndex(x => x.Email);
        b.Entity<UserPreferences>().HasIndex(x => x.UserId).IsUnique();
        b.Entity<UserPreferences>().HasOne(x => x.User).WithOne(x => x.Preferences)
            .HasForeignKey<UserPreferences>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<UserPreferenceRole>().HasKey(x => new { x.UserPreferencesId, x.RoleCode });
        b.Entity<UserPreferenceRole>().Property(x => x.RoleCode).HasMaxLength(32);
        b.Entity<UserPreferenceRole>().HasOne(x => x.Preferences).WithMany(x => x.SelectedRoles)
            .HasForeignKey(x => x.UserPreferencesId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<State>().HasIndex(x => x.Name).IsUnique();
        b.Entity<District>().HasIndex(x => new { x.StateId, x.Name }).IsUnique();
        b.Entity<Village>().HasIndex(x => new { x.DistrictId, x.Name }).IsUnique();
        b.Entity<UserRole>().HasKey(x => new { x.UserId, x.RoleId });
        b.Entity<Role>().HasIndex(x => x.Name).IsUnique();
        b.Entity<RefreshToken>().HasIndex(x => x.TokenHash).IsUnique();
        b.Entity<ExpenseCategory>().Property(x => x.Type).HasMaxLength(32).HasDefaultValue("Expense");
        b.Entity<FarmerCrop>().HasKey(x => x.Id);
        b.Entity<JobApplication>().HasIndex(x => new { x.JobId, x.ApplicantUserId }).IsUnique();
        b.Entity<Review>().HasIndex(x => new { x.LocalServiceId, x.UserId });
        b.Entity<Review>().ToTable(t => t.HasCheckConstraint("CK_Reviews_Rating_1_5", "[Rating] >= 1 AND [Rating] <= 5"));

        b.Entity<Employer>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<JobApplication>().HasOne(x => x.Applicant).WithMany().HasForeignKey(x => x.ApplicantUserId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<LocalServiceProvider>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<LifeTask>().Property(x => x.Title).HasMaxLength(200);
        b.Entity<LifeTask>().Property(x => x.Description).HasMaxLength(1000);
        b.Entity<LifeTask>().Property(x => x.Priority).HasMaxLength(32);
        b.Entity<LifeTask>().Property(x => x.Status).HasMaxLength(32);
        b.Entity<LifeReminder>().Property(x => x.Title).HasMaxLength(200);
        b.Entity<LifeReminder>().Property(x => x.Description).HasMaxLength(1000);
        b.Entity<UserMemory>().HasIndex(x => new { x.UserId, x.Key }).IsUnique();
        b.Entity<UserMemory>().Property(x => x.Key).HasMaxLength(100);
        b.Entity<UserMemory>().Property(x => x.Value).HasMaxLength(2000);
        b.Entity<FamilyGroup>().Property(x => x.Name).HasMaxLength(120);
        b.Entity<FamilyGroup>().HasOne(x => x.Owner).WithMany()
            .HasForeignKey(x => x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<FamilyMember>().HasIndex(x => new { x.FamilyGroupId, x.UserId }).IsUnique();
        b.Entity<FamilyMember>().Property(x => x.Role).HasMaxLength(32);
        b.Entity<FamilyInvitation>().HasIndex(x => new { x.FamilyGroupId, x.InvitedUserId }).IsUnique();
        b.Entity<FamilyMember>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<FamilyInvitation>().HasOne(x => x.InvitedUser).WithMany().HasForeignKey(x => x.InvitedUserId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<LifeDocument>().Property(x => x.Title).HasMaxLength(200);
        b.Entity<LifeDocument>().Property(x => x.Category).HasMaxLength(50);
        b.Entity<LifeDocument>().Property(x => x.StorageReference).HasMaxLength(2048);
        b.Entity<AIActionRequest>().Property(x => x.Intent).HasMaxLength(100);
        if (Database.IsSqlServer())
        {
            b.Entity<AIActionRequest>().Property(x => x.PayloadJson).HasColumnType("nvarchar(max)");
            b.Entity<AuditLog>().Property(x => x.Details).HasColumnType("nvarchar(max)");
        }
        b.Entity<AIActionRequest>().Property(x => x.Status).HasMaxLength(32);
        b.Entity<AIActionApproval>().Property(x => x.Decision).HasMaxLength(32);
        b.Entity<AIActionApproval>().HasIndex(x => x.ActionRequestId).IsUnique();
        b.Entity<AIActionApproval>().HasOne(x => x.ActionRequest).WithMany()
            .HasForeignKey(x => x.ActionRequestId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<AIActionApproval>().HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Transaction>().HasIndex(x => x.AssistantActionId).IsUnique()
            .HasFilter("[AssistantActionId] IS NOT NULL");
        b.Entity<Loan>().HasIndex(x => x.AssistantActionId).IsUnique()
            .HasFilter("[AssistantActionId] IS NOT NULL");
        b.Entity<LifeReminder>().HasIndex(x => x.AssistantActionId).IsUnique()
            .HasFilter("[AssistantActionId] IS NOT NULL");
        b.Entity<Notification>().HasIndex(x => x.SourceReminderId).IsUnique()
            .HasFilter("[SourceReminderId] IS NOT NULL");
        b.Entity<LifeReminder>().Property(x => x.Status).HasMaxLength(32).HasDefaultValue("Pending");
        b.Entity<LoanRepayment>().HasIndex(x => x.LoanId);
        b.Entity<LoanRepayment>().HasOne(x => x.Loan).WithMany().HasForeignKey(x => x.LoanId)
            .OnDelete(DeleteBehavior.Restrict);
        b.Entity<LifeInsight>().Property(x => x.Title).HasMaxLength(200);
        b.Entity<LifeInsight>().Property(x => x.InsightType).HasMaxLength(50);
        b.Entity<CropIssueReport>().Property(x => x.CropName).HasMaxLength(100);
        b.Entity<CropIssueReport>().Property(x => x.Symptoms).HasMaxLength(2000);
        b.Entity<CropIssueReport>().Property(x => x.Status).HasMaxLength(32);
        b.Entity<CropIssueReport>().HasIndex(x => new { x.UserId, x.CreatedAt });
        b.Entity<CropIssueReport>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        var seedTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        b.Entity<Role>().HasData(
            new Role { Id = Guid.Parse("10000000-0000-0000-0000-000000000001"), Name = "Farmer", CreatedAt = seedTime },
            new Role { Id = Guid.Parse("10000000-0000-0000-0000-000000000002"), Name = "Worker", CreatedAt = seedTime },
            new Role { Id = Guid.Parse("10000000-0000-0000-0000-000000000003"), Name = "Family", CreatedAt = seedTime },
            new Role { Id = Guid.Parse("10000000-0000-0000-0000-000000000004"), Name = "Shopkeeper", CreatedAt = seedTime },
            new Role { Id = Guid.Parse("10000000-0000-0000-0000-000000000005"), Name = "Admin", CreatedAt = seedTime });
        b.Entity<ExpenseCategory>().HasData(
            new ExpenseCategory { Id = Guid.Parse("20000000-0000-0000-0000-000000000001"), Name = "Food", Type = "Expense", CreatedAt = seedTime },
            new ExpenseCategory { Id = Guid.Parse("20000000-0000-0000-0000-000000000002"), Name = "Education", Type = "Expense", CreatedAt = seedTime },
            new ExpenseCategory { Id = Guid.Parse("20000000-0000-0000-0000-000000000003"), Name = "Electricity", Type = "Expense", CreatedAt = seedTime },
            new ExpenseCategory { Id = Guid.Parse("20000000-0000-0000-0000-000000000004"), Name = "Medical", Type = "Expense", CreatedAt = seedTime },
            new ExpenseCategory { Id = Guid.Parse("20000000-0000-0000-0000-000000000005"), Name = "Travel", Type = "Expense", CreatedAt = seedTime },
            new ExpenseCategory { Id = Guid.Parse("20000000-0000-0000-0000-000000000006"), Name = "Agriculture", Type = "Expense", CreatedAt = seedTime },
            new ExpenseCategory { Id = Guid.Parse("20000000-0000-0000-0000-000000000007"), Name = "Rent", Type = "Expense", CreatedAt = seedTime },
            new ExpenseCategory { Id = Guid.Parse("20000000-0000-0000-0000-000000000008"), Name = "Household", Type = "Expense", CreatedAt = seedTime },
            new ExpenseCategory { Id = Guid.Parse("20000000-0000-0000-0000-000000000009"), Name = "Other", Type = "Expense", CreatedAt = seedTime },
            new ExpenseCategory { Id = Guid.Parse("20000000-0000-0000-0000-000000000010"), Name = "Income", Type = "Income", CreatedAt = seedTime });

        foreach (var p in b.Model.GetEntityTypes().SelectMany(t => t.GetProperties()))
            if (p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?))
            { p.SetPrecision(18); p.SetScale(2); }

    }

}
