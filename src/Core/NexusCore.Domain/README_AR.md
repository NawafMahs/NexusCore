# NexusCore - نموذج المجال (Domain Model)

## نظرة عامة على النظام

NexusCore هو نظام إدارة صناعي متقدم مبني على مبادئ **Domain-Driven Design (DDD)** و **Clean Architecture**. النظام مصمم لإدارة العمليات الصناعية المعقدة بما في ذلك إدارة الآلات، المراقبة، الوصفات، والمستخدمين.

## جدول المحتويات

1. [نظرة عامة على نموذج المجال](#نظرة-عامة-على-نموذج-المجال)
2. [الكيانات الأساسية](#الكيانات-الأساسية)
3. [الكائنات القيمية](#الكائنات-القيمية)
4. [أحداث المجال](#أحداث-المجال)
5. [استثناءات المجال](#استثناءات-المجال)
6. [الأنماط الرئيسية](#الأنماط-الرئيسية)
7. [أمثلة الاستخدام](#أمثلة-الاستخدام)
8. [الهندسة المعمارية](#الهندسة-المعارية)

## نظرة عامة على نموذج المجال

### رسم تخطيطي للنموذج العام

```mermaid
graph TB
    %% المستخدمون
    User[المستخدم - جذر التجميع]
    UserRoleAssignment[تعيين دور المستخدم]
    UserSession[جلسة المستخدم]
    UserAuditLog[سجل تدقيق المستخدم]
    
    %% الشركات
    Company[الشركة - جذر التجميع]
    Branch[الفرع]
    
    %% الآلات
    Machine[الآلة - جذر التجميع]
    MachineType[نوع الآلة]
    MachineOperationLog[سجل تشغيل الآلة]
    MachineSensor[مستشعر الآلة]
    
    %% الوصفات
    Recipe[الوصفة - جذر التجميع]
    
    %% المستشعرات
    Sensor[المستشعر]
    SensorType[نوع المستشعر]
    SensorReading[قراءة المستشعر]
    
    %% العلاقات
    User --> UserRoleAssignment
    User --> UserSession
    User --> UserAuditLog
    
    Company --> Branch
    Company --> Machine
    Company --> User
    
    Machine --> MachineType
    Machine --> MachineOperationLog
    Machine --> MachineSensor
    Machine --> Recipe
    
    Recipe --> Machine
    
    Sensor --> SensorType
    Sensor --> SensorReading
    MachineSensor --> Sensor
```

## الكيانات الأساسية

### 1. المستخدم (User) - جذر التجميع

المستخدم هو كيان أساسي في النظام يمثل المستخدمين الذين يتفاعلون مع النظام. كل مستخدم له هوية فريدة، بيانات شخصية، أدوار، وجلسات.

#### الخصائص الرئيسية:
- **Username**: اسم المستخدم الفريد
- **Email**: البريد الإلكتروني
- **FullName**: الاسم الكامل
- **PhoneNumber**: رقم الهاتف (اختياري)
- **Department**: القسم (اختياري)
- **JobTitle**: المسمى الوظيفي (اختياري)
- **EmployeeId**: معرف الموظف (اختياري)
- **IsActive**: حالة النشاط
- **IsLocked**: حالة القفل
- **CreatedAt**: تاريخ الإنشاء
- **LastModifiedAt**: آخر تعديل
- **LastLoginAt**: آخر تسجيل دخول
- **FailedLoginAttempts**: محاولات تسجيل الدخول الفاشلة
- **ExpiresAt**: تاريخ انتهاء الصلاحية

#### السلوكيات الرئيسية:
```csharp
// إدارة البيانات الشخصية
public void SetUsername(string username)
public void SetEmail(string email)
public void SetFullName(string fullName)

// إدارة الحالة
public void Activate()
public void Deactivate()
public void Lock()
public void Unlock()

// إدارة الجلسات
public void RecordSuccessfulLogin()
public void RecordFailedLogin()
public void Logout()
public void TerminateAllSessions()

// إدارة الأدوار
public void AddRole(string role, string assignedBy)
public void RemoveRole(string role)
public bool HasRole(string role)
public bool HasAnyRole(params string[] roles)

// إدارة الصلاحيات
public bool CanPerformActions()
public bool IsExpired()
```

#### قواعد العمل:
- يجب أن يكون اسم المستخدم فريداً في النظام
- يجب أن يكون البريد الإلكتروني صحيحاً وفريداً
- لا يمكن للمستخدم المقفل تسجيل الدخول
- المستخدم المنتهية صلاحيته لا يمكنه أداء أي إجراءات
- يتم تسجيل جميع الإجراءات في سجل التدقيق

### 2. الشركة (Company) - جذر التجميع

الشركة تمثل المؤسسة الصناعية التي تمتلك وتشغل الآلات والمعدات.

#### الخصائص الرئيسية:
- **Name**: اسم الشركة
- **Code**: رمز الشركة
- **Address**: عنوان الشركة
- **PhoneNumber**: رقم الهاتف
- **Email**: البريد الإلكتروني
- **IsActive**: حالة النشاط
- **CreatedAt**: تاريخ الإنشاء
- **Branches**: الفروع

#### السلوكيات الرئيسية:
```csharp
// إدارة البيانات الأساسية
public void SetName(string name)
public void SetAddress(Address address)
public void SetPhoneNumber(string phoneNumber)
public void SetEmail(string email)

// إدارة الحالة
public void Activate()
public void Deactivate()

// إدارة الفروع
public void AddBranch(Branch branch)
public void RemoveBranch(Guid branchId)
```

### 3. الآلة (Machine) - جذر التجميع

الآلة هي الكيان المركزي في النظام، تمثل المعدات الصناعية مع إدارة شاملة لحالتها وعملياتها.

#### الخصائص الرئيسية:
- **SerialNumber**: الرقم التسلسلي
- **Name**: اسم الآلة
- **Status**: حالة الآلة (MachineStatus)
- **MachineTypeRef**: مرجع نوع الآلة
- **BranchRef**: مرجع الفرع
- **CurrentRecipe**: الوصفة الحالية
- **TotalOperatingHours**: إجمالي ساعات التشغيل
- **LastMaintenanceAt**: آخر صيانة
- **NextMaintenanceAt**: الصيانة القادمة

#### رسم تخطيطي لحالة الآلة:

```mermaid
stateDiagram-v2
    [*] --> Offline: إنشاء الآلة
    Offline --> Online: تشغيل الآلة
    Online --> Producing: بدء الإنتاج
    Producing --> Online: إيقاف الإنتاج
    Online --> Maintenance: بدء الصيانة
    Maintenance --> Online: انتهاء الصيانة
    Online --> Error: حدوث خطأ
    Error --> Online: إصلاح الخطأ
    Online --> Offline: إيقاف الآلة
    Producing --> Error: خطأ أثناء الإنتاج
    Maintenance --> Offline: إيقاف للصيانة
```

#### السلوكيات الرئيسية:
```csharp
// إدارة الحالة
public void BringOnline(string @operator)
public void TakeOffline(string @operator, string? reason = null)
public void StartProduction(string @operator)
public void StopProduction(string @operator, string? reason = null)

// إدارة الصيانة
public void StartMaintenance(string @operator, string? reason = null)
public void CompleteMaintenance(string @operator, string? notes = null)

// إدارة الأخطاء
public void ReportError(string @operator, string errorMessage, string severity)
public void ResolveError(string @operator, string resolution)

// إدارة التشغيل
public void UpdateOperatingHours(decimal hours)
public void RecordProductionCycle(string @operator, int quantity)
```

### 4. الوصفة (Recipe) - جذر التجميع

الوصفة تمثل تعليمات التصنيع للآلة، مع إدارة الإصدارات والموافقات.

#### الخصائص الرئيسية:
- **Name**: اسم الوصفة
- **Code**: رمز الوصفة
- **Version**: الإصدار
- **IsApproved**: حالة الموافقة
- **HeatingTemperature**: درجة حرارة التسخين
- **CoolingTemperature**: درجة حرارة التبريد
- **PouringTemperature**: درجة حرارة الصب
- **Steps**: خطوات الوصفة

#### رسم تخطيطي لدورة حياة الوصفة:

```mermaid
stateDiagram-v2
    [*] --> Draft: إنشاء الوصفة
    Draft --> UnderReview: إرسال للمراجعة
    UnderReview --> Approved: الموافقة
    UnderReview --> Rejected: الرفض
    Approved --> Active: تفعيل الوصفة
    Active --> Deprecated: إهمال الوصفة
    Active --> Draft: تعديل الوصفة
    Rejected --> Draft: إعادة التعديل
```

## الكائنات القيمية

### 1. حالة الآلة (MachineStatus)

يمثل حالة تشغيل الآلة ككائن قيمي ثابت:

```csharp
public class MachineStatus : ValueObject
{
    public static readonly MachineStatus Offline = new("Offline", "OFF");
    public static readonly MachineStatus Online = new("Online", "ON");
    public static readonly MachineStatus Producing = new("Producing", "PROD");
    public static readonly MachineStatus Maintenance = new("Maintenance", "MAINT");
    public static readonly MachineStatus Error = new("Error", "ERR");
    
    public string Name { get; }
    public string Code { get; }
    
    // منطق الانتقال بين الحالات
    public bool CanTransitionTo(MachineStatus newStatus)
}
```

### 2. العنوان (Address)

يمثل عنوان الشركة أو الفرع:

```csharp
public class Address : ValueObject
{
    public string Street { get; }
    public string City { get; }
    public string State { get; }
    public string PostalCode { get; }
    public string Country { get; }
    
    protected override IEnumerable<object> GetEqualityComponents()
}
```

### 3. درجة الحرارة (Temperature)

يمثل قياس درجة الحرارة مع إمكانية التحويل بين الوحدات:

```csharp
public sealed record Temperature
{
    private readonly decimal _value;
    private readonly TemperatureUnit _unit;
    
    public decimal Value => _value;
    public TemperatureUnit Unit => _unit;
    
    public decimal ToCelsius()
    public decimal ToFahrenheit()
    public decimal ToKelvin()
    
    public static Temperature FromCelsius(decimal value)
    public static Temperature FromFahrenheit(decimal value)
}
```

### 4. الدور (UserRole)

يمثل دور المستخدم في النظام مع الصلاحيات:

```csharp
public class UserRole : ValueObject
{
    public static readonly UserRole SuperAdmin = new("SuperAdmin", "مدير النظام الكامل", true, new[] { "*" });
    public static readonly UserRole Admin = new("Admin", "مدير النظام", true, new[] { "Users.*", "Companies.*", "Machines.*" });
    public static readonly UserRole Operator = new("Operator", "مشغل الآلة", true, new[] { "Machines.Operate", "Sensors.Read" });
    public static readonly UserRole Viewer = new("Viewer", "مشاهد", true, new[] { "Reports.View", "Sensors.Read" });
    
    public string Role { get; }
    public string Description { get; }
    public IReadOnlyCollection<string> Permissions { get; }
    public bool IsSystemRole { get; }
    
    public bool HasPermission(string permission)
    public bool HasAnyPermission(params string[] permissions)
}
```

## أحداث المجال

### 1. أحداث المستخدم

#### حدث إنشاء المستخدم (UserCreatedEvent)
```csharp
public sealed class UserCreatedEvent : DomainEvent
{
    public string Username { get; }
    public string Email { get; }
    public string FullName { get; }
    public string CreatedBy { get; }
    
    public UserCreatedEvent(Guid userId, string username, string email, string fullName, string createdBy)
        : base(userId, "User")
}
```

#### حدث تسجيل الدخول (UserLoginEvent)
```csharp
public sealed class UserLoginEvent : DomainEvent
{
    public string Username { get; }
    public string IpAddress { get; }
    public string? UserAgent { get; }
    public bool IsSuccessful { get; }
    public string? FailureReason { get; }
}
```

#### حدث تغيير الدور (UserRoleChangedEvent)
```csharp
public sealed class UserRoleChangedEvent : DomainEvent
{
    public string Username { get; }
    public string Role { get; }
    public string Action { get; } // "Added" or "Removed"
    public string ChangedBy { get; }
}
```

### 2. أحداث الآلة

#### حدث تشغيل الآلة (MachineBroughtOnlineEvent)
```csharp
public sealed class MachineBroughtOnlineEvent : DomainEvent
{
    public string SerialNumber { get; }
    public string PreviousStatus { get; }
    public string Operator { get; }
    public Guid MachineTypeRef { get; }
    public Guid BranchRef { get; }
}
```

#### حدث بدء الإنتاج (ProductionStartedEvent)
```csharp
public sealed class ProductionStartedEvent : DomainEvent
{
    public string SerialNumber { get; }
    public string RecipeName { get; }
    public string Operator { get; }
    public DateTime StartedAt { get; }
}
```

### 3. أحداث الوصفة

#### حدث إنشاء الوصفة (RecipeCreatedEvent)
```csharp
public sealed class RecipeCreatedEvent : DomainEvent
{
    public string Code { get; }
    public string Name { get; }
    public decimal HeatingTemperature { get; }
    public decimal CoolingTemperature { get; }
    public decimal PouringTemperature { get; }
    public int Version { get; }
    public bool IsActive { get; }
}
```

### 4. أحداث المستشعر

#### حدث تجاوز العتبة (SensorThresholdExceededEvent)
```csharp
public sealed class SensorThresholdExceededEvent : DomainEvent
{
    public string SensorName { get; }
    public decimal CurrentValue { get; }
    public decimal ThresholdValue { get; }
    public string ThresholdType { get; } // "High" or "Low"
    public string Severity { get; }
    public TimeSpan? DurationBeyondThreshold { get; }
}
```

### رسم تخطيطي لتدفق الأحداث:

```mermaid
graph LR
    %% أحداث المستخدم
    UserCreated[إنشاء المستخدم] --> UserEvents[أحداث المستخدم]
    UserLogin[تسجيل الدخول] --> UserEvents
    UserRoleChange[تغيير الدور] --> UserEvents
    
    %% أحداث الآلة
    MachineOnline[تشغيل الآلة] --> MachineEvents[أحداث الآلة]
    ProductionStart[بدء الإنتاج] --> MachineEvents
    MachineError[خطأ الآلة] --> MachineEvents
    
    %% أحداث الوصفة
    RecipeCreated[إنشاء الوصفة] --> RecipeEvents[أحداث الوصفة]
    RecipeApproved[موافقة الوصفة] --> RecipeEvents
    
    %% أحداث المستشعر
    ThresholdExceeded[تجاوز العتبة] --> SensorEvents[أحداث المستشعر]
    
    %% معالجة الأحداث
    UserEvents --> EventHandler[معالج الأحداث]
    MachineEvents --> EventHandler
    RecipeEvents --> EventHandler
    SensorEvents --> EventHandler
    
    EventHandler --> Notification[الإشعارات]
    EventHandler --> Audit[التدقيق]
    EventHandler --> Integration[التكامل الخارجي]
```

## استثناءات المجال

### 1. الاستثناءات الأساسية

#### استثناء المجال الأساسي (DomainException)
```csharp
public abstract class DomainException : Exception
{
    public string ErrorCode { get; }
    public string Field { get; }
    public Dictionary<string, object> Details { get; }
    
    protected DomainException(string message, string errorCode, string? field = null)
        : base(message)
    
    public DomainException WithDetail(string key, object value)
}
```

### 2. استثناءات المستخدم

#### استثناء اسم المستخدم غير صحيح (InvalidUsernameException)
```csharp
public sealed class InvalidUsernameException : DomainException
{
    public string InvalidUsername { get; }
    public string ValidationRule { get; }
    
    // طرق المصنع للسيناريوهات الشائعة
    public static InvalidUsernameException Empty(string username)
    public static InvalidUsernameException TooShort(string username, int minLength)
    public static InvalidUsernameException TooLong(string username, int maxLength)
    public static InvalidUsernameException InvalidCharacters(string username)
    public static InvalidUsernameException Duplicate(string username)
}
```

#### استثناء البريد الإلكتروني غير صحيح (InvalidEmailException)
```csharp
public sealed class InvalidEmailException : DomainException
{
    public string InvalidEmail { get; }
    public string ValidationRule { get; }
    
    public static InvalidEmailException Empty(string email)
    public static InvalidEmailException InvalidFormat(string email)
    public static InvalidEmailException Duplicate(string email)
}
```

### 3. استثناءات الآلة

#### استثناء حالة الآلة غير صحيحة (InvalidMachineStateException)
```csharp
public sealed class InvalidMachineStateException : DomainException
{
    public Guid MachineId { get; }
    public string CurrentState { get; }
    public string AttemptedOperation { get; }
    public string? RequiredState { get; }
    
    public static InvalidMachineStateException CannotStartProduction(Guid machineId, string currentState)
    public static InvalidMachineStateException CannotTakeOffline(Guid machineId, string currentState)
}
```

### 4. استثناءات الوصفة

#### استثناء درجة حرارة الوصفة غير صحيحة (InvalidRecipeTemperatureException)
```csharp
public sealed class InvalidRecipeTemperatureException : DomainException
{
    public string RecipeName { get; }
    public decimal InvalidTemperature { get; }
    public string TemperatureType { get; }
    public RecipeTemperatures? RelatedTemperatures { get; }
    
    public static InvalidRecipeTemperatureException HeatingTooHigh(string recipeName, decimal temperature)
    public static InvalidRecipeTemperatureException CoolingTooLow(string recipeName, decimal temperature)
}
```

### رسم تخطيطي لتسلسل الاستثناءات:

```mermaid
graph TD
    %% الاستثناءات الأساسية
    Exception[Exception] --> DomainException[DomainException]
    
    %% استثناءات المستخدم
    DomainException --> UserExceptions[استثناءات المستخدم]
    UserExceptions --> InvalidUsername[InvalidUsernameException]
    UserExceptions --> InvalidEmail[InvalidEmailException]
    UserExceptions --> InvalidFullName[InvalidFullNameException]
    UserExceptions --> UserAccount[UserAccountException]
    
    %% استثناءات الآلة
    DomainException --> MachineExceptions[استثناءات الآلة]
    MachineExceptions --> InvalidMachineState[InvalidMachineStateException]
    MachineExceptions --> InvalidMachineOperation[InvalidMachineOperationException]
    
    %% استثناءات الوصفة
    DomainException --> RecipeExceptions[استثناءات الوصفة]
    RecipeExceptions --> InvalidRecipeTemperature[InvalidRecipeTemperatureException]
    RecipeExceptions --> InvalidRecipeStep[InvalidRecipeStepException]
    
    %% استثناءات المستشعر
    DomainException --> SensorExceptions[استثناءات المستشعر]
    SensorExceptions --> InvalidSensorReading[InvalidSensorReadingException]
    SensorExceptions --> InvalidSensorThreshold[InvalidSensorThresholdException]
    
    %% استثناءات الشركة
    DomainException --> CompanyExceptions[استثناءات الشركة]
    CompanyExceptions --> InvalidCompanyName[InvalidCompanyNameException]
    CompanyExceptions --> InvalidCompanyCode[InvalidCompanyCodeException]
```

## الأنماط الرئيسية

### 1. نمط جذر التجميع (Aggregate Root Pattern)

كل كيان رئيسي في النظام هو جذر تجميع يدير الكيانات الفرعية:

```csharp
public abstract class AggregateRoot : BaseEntity
{
    private readonly List<DomainEvent> _domainEvents = new();
    
    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    
    protected void AddDomainEvent(DomainEvent domainEvent)
    protected void RemoveDomainEvent(DomainEvent domainEvent)
    public void ClearDomainEvents()
}
```

### 2. نمط الكائن القيمي (Value Object Pattern)

الكائنات القيمية غير قابلة للتغيير وتمثل قيماً بدلاً من هويات:

```csharp
public abstract class ValueObject
{
    protected abstract IEnumerable<object> GetEqualityComponents();
    
    public override bool Equals(object? obj)
    public override int GetHashCode()
    public static bool operator ==(ValueObject left, ValueObject right)
    public static bool operator !=(ValueObject left, ValueObject right)
}
```

### 3. نمط الأحداث (Domain Event Pattern)

الأحداث تمثل التغييرات المهمة في المجال:

```csharp
public abstract class DomainEvent
{
    public Guid EventId { get; }
    public DateTime OccurredAt { get; }
    public Guid AggregateId { get; }
    public string AggregateType { get; }
    public int EventVersion { get; }
    public string? TriggeredBy { get; protected set; }
    public Guid? CorrelationId { get; protected set; }
    public Dictionary<string, object> Metadata { get; }
}
```

### 4. نمط آلة الحالة (State Machine Pattern)

الآلات تستخدم آلة حالة لإدارة الانتقالات بين الحالات:

```csharp
public class MachineStatus : ValueObject
{
    public bool CanTransitionTo(MachineStatus newStatus)
    {
        return (this, newStatus) switch
        {
            (var current, var next) when current == Offline && next == Online => true,
            (var current, var next) when current == Online && next == Producing => true,
            (var current, var next) when current == Producing && next == Online => true,
            // ... المزيد من القواعد
            _ => false
        };
    }
}
```

### 5. نمط التحكم في الوصول المبني على الأدوار (RBAC)

النظام يستخدم نظام أدوار متقدم لإدارة الصلاحيات:

```csharp
public class UserRole : ValueObject
{
    public bool HasPermission(string permission)
    {
        if (Permissions.Contains("*")) return true;
        return Permissions.Any(p => p == permission || p.EndsWith(".*") && permission.StartsWith(p[..^2]));
    }
}
```

### 6. نمط سجل التدقيق (Audit Trail Pattern)

جميع الإجراءات المهمة يتم تسجيلها:

```csharp
public class UserAuditLog : BaseEntity
{
    public string Message { get; private set; }
    public string Category { get; private set; }
    public string Action { get; private set; }
    public string PerformedBy { get; private set; }
    public DateTime PerformedAt { get; private set; }
    public string? Details { get; private set; }
    public string? IpAddress { get; private set; }
    public string Severity { get; private set; }
}
```

### 7. نمط إدارة الجلسات (Session Management)

النظام يدير جلسات المستخدمين بشكل آمن:

```csharp
public class UserSession : BaseEntity
{
    public string SessionToken { get; private set; }
    public string? RefreshToken { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsActive { get; private set; }
    
    public bool IsExpired() => DateTime.UtcNow > ExpiresAt;
    public void Terminate(string reason = "Session terminated")
}
```

## أمثلة الاستخدام

### 1. إدارة المستخدمين والمصادقة

```csharp
// إنشاء مستخدم جديد
var user = new User("ahmed.ali", "ahmed.ali@company.com", "أحمد علي", "admin");

// إضافة دور للمستخدم
user.AddRole("Operator", "admin");

// تسجيل الدخول
user.RecordSuccessfulLogin();

// التحقق من الصلاحيات
if (user.HasRole("Operator") && user.CanPerformActions())
{
    // السماح بالوصول
}
```

### 2. إدارة الآلات والإنتاج

```csharp
// تشغيل الآلة
machine.BringOnline("ahmed.ali");

// بدء الإنتاج
machine.StartProduction("ahmed.ali");

// مراقبة المستشعرات
foreach (var sensor in machine.Sensors)
{
    var reading = sensor.EvaluateReading(currentValue);
    if (reading.IsThresholdExceeded)
    {
        // إرسال تنبيه
    }
}
```

### 3. إدارة الوصفات

```csharp
// إنشاء وصفة جديدة
var recipe = new Recipe("وصفة الصب الأساسية", "BASIC_CAST", 1200, 800, 1100);

// الموافقة على الوصفة
recipe.Approve("quality.manager");

// استنساخ الوصفة
var newVersion = recipe.Clone();
newVersion.SetTemperatures(1250, 850, 1150);
```

### 4. مراقبة المستشعرات

```csharp
// تسجيل قراءة جديدة
sensor.AddReading(new Temperature(75.5m, TemperatureUnit.Celsius), DateTime.UtcNow);

// تقييم القراءة
var evaluation = sensor.EvaluateReading(75.5m);
if (evaluation.Status == ThresholdStatus.Warning)
{
    // إرسال تنبيه تحذيري
}
```

## الهندسة المعمارية

### 1. طبقات النظام

```
┌─────────────────────────────────────┐
│           Presentation Layer        │ ← واجهات المستخدم والـ API
├─────────────────────────────────────┤
│           Application Layer         │ ← حالات الاستخدام والخدمات
├─────────────────────────────────────┤
│            Domain Layer             │ ← منطق الأعمال والكيانات
├─────────────────────────────────────┤
│         Infrastructure Layer        │ ← قاعدة البيانات والخدمات الخارجية
└─────────────────────────────────────┘
```

### 2. مبادئ التصميم

#### مبدأ المسؤولية الواحدة (Single Responsibility Principle)
كل كيان له مسؤولية واحدة واضحة:
- `User`: إدارة بيانات المستخدم والجلسات
- `Machine`: إدارة حالة الآلة وعملياتها
- `Recipe`: إدارة تعليمات التصنيع

#### مبدأ الإغلاق للتوسيع (Open/Closed Principle)
النظام مفتوح للتوسيع ومغلق للتعديل:
- إضافة أنواع جديدة من المستشعرات
- إضافة حالات جديدة للآلات
- إضافة أدوار جديدة للمستخدمين

#### مبدأ عكس التبعيات (Dependency Inversion Principle)
الطبقات العليا لا تعتمد على الطبقات السفلية:
- `Domain` لا يعتمد على `Infrastructure`
- `Application` يعتمد على واجهات `Domain`

### 3. إدارة الأحداث

```mermaid
sequenceDiagram
    participant User as المستخدم
    participant Machine as الآلة
    participant EventBus as حافلة الأحداث
    participant Handlers as معالجات الأحداث
    
    User->>Machine: تشغيل الآلة
    Machine->>Machine: تحديث الحالة
    Machine->>EventBus: إرسال حدث MachineBroughtOnlineEvent
    EventBus->>Handlers: توزيع الحدث
    Handlers->>Handlers: تحديث الإحصائيات
    Handlers->>Handlers: إرسال إشعارات
    Handlers->>Handlers: تسجيل التدقيق
```

### 4. إدارة الحالة

النظام يستخدم نمط آلة الحالة لإدارة الانتقالات المعقدة:

```csharp
public class MachineStateManager
{
    private readonly Dictionary<MachineStatus, List<MachineStatus>> _allowedTransitions;
    
    public bool CanTransition(MachineStatus from, MachineStatus to)
    {
        return _allowedTransitions.ContainsKey(from) && 
               _allowedTransitions[from].Contains(to);
    }
    
    public void ValidateTransition(MachineStatus from, MachineStatus to)
    {
        if (!CanTransition(from, to))
        {
            throw new InvalidMachineStateException(
                $"Cannot transition from {from.Name} to {to.Name}");
        }
    }
}
```

## الخلاصة

NexusCore يمثل نظاماً متقدماً لإدارة العمليات الصناعية مبني على مبادئ DDD الصلبة. النظام يوفر:

1. **نموذج مجال غني**: كيانات مع سلوكيات متقدمة وقواعد عمل واضحة
2. **إدارة أحداث شاملة**: تتبع جميع التغييرات المهمة في النظام
3. **معالجة أخطاء متقدمة**: استثناءات مفصلة مع معلومات سياقية غنية
4. **أمان متقدم**: نظام أدوار وصلاحيات متطور
5. **قابلية التوسع**: تصميم مرن يسمح بإضافة ميزات جديدة
6. **أداء عالي**: استخدام أنماط تصميم محسنة للأداء

هذا النظام يوفر أساساً قوياً للتطبيقات الصناعية المعقدة مع الحفاظ على قابلية الصيانة والتطوير.
