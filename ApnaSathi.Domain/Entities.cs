namespace ApnaSathi.Domain;

public abstract class AuditableEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class User : AuditableEntity
{
    public string FullName { get; set; } = "";
    public string MobileNumber { get; set; } = "";
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = "";
    public Guid? VillageId { get; set; }
    public Village? Village { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public UserProfile? Profile { get; set; }
    public UserPreferences? Preferences { get; set; }
}
public sealed class Role : AuditableEntity { public string Name { get; set; } = ""; public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>(); }
public sealed class UserRole { public Guid UserId { get; set; } public User User { get; set; } = null!; public Guid RoleId { get; set; } public Role Role { get; set; } = null!; }
public sealed class RefreshToken : AuditableEntity { public Guid UserId { get; set; } public User User { get; set; } = null!; public string TokenHash { get; set; } = ""; public DateTime ExpiresAt { get; set; } public DateTime? RevokedAt { get; set; } public string? ReplacedByTokenHash { get; set; } }
public sealed class State : AuditableEntity { public string Name { get; set; } = ""; public ICollection<District> Districts { get; set; } = new List<District>(); }
public sealed class District : AuditableEntity { public string Name { get; set; } = ""; public Guid StateId { get; set; } public State State { get; set; } = null!; public ICollection<Village> Villages { get; set; } = new List<Village>(); }
public sealed class Village : AuditableEntity { public string Name { get; set; } = ""; public string? PinCode { get; set; } public Guid DistrictId { get; set; } public District District { get; set; } = null!; }
public sealed class UserProfile : AuditableEntity { public Guid UserId { get; set; } public User User { get; set; } = null!; public string UserType { get; set; } = ""; public string? Address { get; set; } public string? Phone { get; set; } }
public sealed class Contact : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string FullName { get; set; } = "";
    public string MobileNumber { get; set; } = "";
    public string? Email { get; set; }
    public string? Relationship { get; set; }
    public string? Notes { get; set; }
}
public sealed class UserPreferences : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string PreferredLanguage { get; set; } = "hi";
    public bool PersonalizationEnabled { get; set; }
    public bool OnboardingCompleted { get; set; }
    public ICollection<UserPreferenceRole> SelectedRoles { get; set; } = new List<UserPreferenceRole>();
}
public sealed class UserPreferenceRole
{
    public Guid UserPreferencesId { get; set; }
    public UserPreferences Preferences { get; set; } = null!;
    public string RoleCode { get; set; } = "";
}
public sealed class FarmerProfile : AuditableEntity { public Guid UserId { get; set; } public User User { get; set; } = null!; public decimal LandArea { get; set; } public string? ContactInformation { get; set; } }
public sealed class Crop : AuditableEntity { public string Name { get; set; } = ""; public string? Category { get; set; } }
public sealed class FarmerCrop : AuditableEntity { public Guid FarmerProfileId { get; set; } public FarmerProfile FarmerProfile { get; set; } = null!; public Guid CropId { get; set; } public Crop Crop { get; set; } = null!; public decimal Area { get; set; } }
public sealed class Mandi : AuditableEntity { public string Name { get; set; } = ""; public Guid DistrictId { get; set; } public District District { get; set; } = null!; }
public sealed class MandiPrice : AuditableEntity { public Guid MandiId { get; set; } public Mandi Mandi { get; set; } = null!; public Guid CropId { get; set; } public Crop Crop { get; set; } = null!; public decimal MinimumPrice { get; set; } public decimal MaximumPrice { get; set; } public decimal ModalPrice { get; set; } public DateTime PriceDate { get; set; } public string DataSource { get; set; } = ""; }
public sealed class WeatherRecord : AuditableEntity { public Guid DistrictId { get; set; } public District District { get; set; } = null!; public decimal Temperature { get; set; } public decimal RainProbability { get; set; } public decimal Humidity { get; set; } public DateTime ForecastDate { get; set; } }
public sealed class FarmingExpense : AuditableEntity { public Guid FarmerProfileId { get; set; } public FarmerProfile FarmerProfile { get; set; } = null!; public string Category { get; set; } = ""; public decimal Amount { get; set; } public DateTime ExpenseDate { get; set; } public string? Description { get; set; } }
public sealed class FarmingSale : AuditableEntity { public Guid FarmerProfileId { get; set; } public FarmerProfile FarmerProfile { get; set; } = null!; public Guid CropId { get; set; } public Crop Crop { get; set; } = null!; public decimal Amount { get; set; } public decimal Quantity { get; set; } public DateTime SaleDate { get; set; } }
public sealed class Employer : AuditableEntity { public Guid UserId { get; set; } public User User { get; set; } = null!; public string CompanyName { get; set; } = ""; public string? ContactDetails { get; set; } }
public sealed class Job : AuditableEntity { public Guid EmployerId { get; set; } public Employer Employer { get; set; } = null!; public string Title { get; set; } = ""; public string Location { get; set; } = ""; public decimal? Salary { get; set; } public string JobType { get; set; } = ""; public string? Description { get; set; } public bool IsVerified { get; set; } }
public sealed class JobApplication : AuditableEntity { public Guid JobId { get; set; } public Job Job { get; set; } = null!; public Guid ApplicantUserId { get; set; } public User Applicant { get; set; } = null!; public string Status { get; set; } = "Applied"; }
public sealed class ExpenseCategory : AuditableEntity { public string Name { get; set; } = ""; public string Type { get; set; } = "Expense"; }
public sealed class Transaction : AuditableEntity { public Guid UserId { get; set; } public User User { get; set; } = null!; public string Type { get; set; } = ""; public decimal Amount { get; set; } public Guid ExpenseCategoryId { get; set; } public ExpenseCategory? Category { get; set; } public DateTime TransactionDate { get; set; } public string? Description { get; set; } public Guid? AssistantActionId { get; set; } }
public sealed class Loan : AuditableEntity { public Guid UserId { get; set; } public User User { get; set; } = null!; public string Direction { get; set; } = ""; public decimal PrincipalAmount { get; set; } public decimal RepaidAmount { get; set; } public string Counterparty { get; set; } = ""; public DateTime? DueDate { get; set; } public Guid? AssistantActionId { get; set; } }
public sealed class LoanRepayment : AuditableEntity { public Guid LoanId { get; set; } public Loan Loan { get; set; } = null!; public decimal Amount { get; set; } public DateTime RepaymentDate { get; set; } }
public sealed class GovernmentScheme : AuditableEntity { public string Name { get; set; } = ""; public string Category { get; set; } = ""; public string? EligibilitySummary { get; set; } public string OfficialUrl { get; set; } = ""; public DateTime? LastVerifiedAt { get; set; } }
public sealed class SchemeDocument : AuditableEntity { public Guid SchemeId { get; set; } public GovernmentScheme Scheme { get; set; } = null!; public string DocumentName { get; set; } = ""; public string? Description { get; set; } }
public sealed class LocalServiceProvider : AuditableEntity { public Guid UserId { get; set; } public User User { get; set; } = null!; public string Name { get; set; } = ""; public string? Phone { get; set; } public Guid VillageId { get; set; } public Village Village { get; set; } = null!; }
public sealed class LocalService : AuditableEntity { public Guid ProviderId { get; set; } public LocalServiceProvider Provider { get; set; } = null!; public string Category { get; set; } = ""; public string Title { get; set; } = ""; public string? Description { get; set; } public string? PinCode { get; set; } }
public sealed class Review : AuditableEntity { public Guid LocalServiceId { get; set; } public LocalService LocalService { get; set; } = null!; public Guid UserId { get; set; } public int Rating { get; set; } public string? Comment { get; set; } }
public sealed class Notification : AuditableEntity { public Guid UserId { get; set; } public User User { get; set; } = null!; public string Title { get; set; } = ""; public string Message { get; set; } = ""; public bool IsRead { get; set; } public Guid? SourceReminderId { get; set; } }
public sealed class AIConversation : AuditableEntity { public Guid UserId { get; set; } public User User { get; set; } = null!; public string Prompt { get; set; } = ""; public string Response { get; set; } = ""; }
public sealed class AuditLog : AuditableEntity { public Guid? ActorUserId { get; set; } public string Action { get; set; } = ""; public string EntityName { get; set; } = ""; public string? EntityId { get; set; } public string? Details { get; set; } }

public sealed class LifeTask : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime DueAt { get; set; }
    public string Priority { get; set; } = "Normal";
    public string Status { get; set; } = "Pending";
}

public sealed class LifeReminder : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime RemindAt { get; set; }
    public string SourceType { get; set; } = "Manual";
    public Guid? SourceId { get; set; }
    public bool IsDismissed { get; set; }
    public string Status { get; set; } = "Pending";
    public Guid? AssistantActionId { get; set; }
}

public sealed class UserMemory : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Key { get; set; } = "";
    public string Value { get; set; } = "";
    public bool PersonalizationEnabled { get; set; }
}

public sealed class FamilyGroup : AuditableEntity
{
    public Guid OwnerUserId { get; set; }
    public User Owner { get; set; } = null!;
    public string Name { get; set; } = "";
}

public sealed class FamilyMember : AuditableEntity
{
    public Guid FamilyGroupId { get; set; }
    public FamilyGroup FamilyGroup { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Role { get; set; } = "Member";
}

public sealed class FamilyInvitation : AuditableEntity
{
    public Guid FamilyGroupId { get; set; }
    public FamilyGroup FamilyGroup { get; set; } = null!;
    public Guid InvitedUserId { get; set; }
    public User InvitedUser { get; set; } = null!;
    public string Status { get; set; } = "Pending";
}

public sealed class LifeDocument : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Title { get; set; } = "";
    public string Category { get; set; } = "Other";
    public DateTime? ExpiryDate { get; set; }
    public string? StorageReference { get; set; }
}

public sealed class AIActionRequest : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Intent { get; set; } = "";
    public string PayloadJson { get; set; } = "{}";
    public string Status { get; set; } = "PendingApproval";
}

public sealed class AIActionApproval : AuditableEntity
{
    public Guid ActionRequestId { get; set; }
    public AIActionRequest ActionRequest { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Decision { get; set; } = "";
    public DateTime DecisionAt { get; set; } = DateTime.UtcNow;
}

public sealed class LifeInsight : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public string InsightType { get; set; } = "";
}

public sealed class CropIssueReport : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string CropName { get; set; } = "";
    public string Symptoms { get; set; } = "";
    public string Status { get; set; } = "Submitted";
}
