// Enum for measurement unit types


public enum ResultStatus
{
    Ok,
    Error,
    Forbidden,
    Unauthorized,
    Invalid,
    NotFound,
    Conflict,
    CriticalError,
    Unavailable
}
public enum ValidationSeverity
{
    Error,
    Warning,
    Info
}
public enum MeasurementUnitType
{
    Temperature = 1,      // For temperature sensors
    Boolean = 2,         // For digital on/off sensors
    Percentage = 3,      // For future use (humidity, etc.)
    Pressure = 4,        // For future pressure sensors
    Flow = 5            // For future flow sensors
}

// Enum for specific units
public enum TemperatureUnit
{
    Celsius = 1,         // °C
    Fahrenheit = 2,      // °F
    Kelvin = 3          // K
}

// Enum for sensor types in your system
public enum SensorTypeEnum
{
    TankBottomTemp = 1,   // T-1 - Temperature in °C
    TankWallTemp = 2,     // T-2 - Temperature in °C  
    PumpTemp = 3,         // T-3 - Temperature in °C
    FountainTemp = 4,     // T-4 - Temperature in °C
    Pedal = 5,           // Digital Boolean (0/1)
    CoverSensor = 6,     // Digital Boolean (0/1)
    EmergencyStop = 7    // Digital Boolean (0/1)
}
// Better approach - use enums for actual logic
public enum DeviceState : byte
{
    Off = 0,
    On = 1
}

public enum MotorStatus
{
    Stopped = 0,
    Running = 1,
    Error = 2,
    Maintenance = 3
}

public enum HeaterStatus
{
    Off = 0,
    Heating = 1,
    Cooling = 2,
    Idle = 3
}

public enum SensorState
{
    Normal = 0,
    Triggered = 1
}
public enum EventTypeEnum
{
    // Machine Operations
    MachineStart = 1,           // بدء تشغيل الماكينة
    MachineStop = 2,            // إيقاف الماكينة
    MachinePause = 3,           // إيقاف مؤقت
    MachineResume = 4,          // استئناف التشغيل

    // Production Events
    ProductionStart = 10,       // بدء الإنتاج
    ProductionComplete = 11,    // اكتمال الإنتاج
    BatchStart = 12,            // بدء دفعة جديدة
    BatchComplete = 13,         // اكتمال الدفعة

    // Safety Events
    EmergencyStop = 20,         // إيقاف طارئ
    SafetyInterlock = 21,      // قفل أمان
    CoverOpened = 22,           // فتح الغطاء
    CoverClosed = 23,           // إغلاق الغطاء

    // Maintenance Events
    MaintenanceStart = 30,      // بدء الصيانة
    MaintenanceComplete = 31,   // اكتمال الصيانة
    CalibrationStart = 32,     // بدء المعايرة
    CalibrationComplete = 33,  // اكتمال المعايرة

    // Error Events
    SensorError = 40,           // خطأ في جهاز الاستشعار
    CommunicationError = 41,    // خطأ في الاتصال
    TemperatureError = 42,      // خطأ في درجة الحرارة
    SystemError = 43,           // خطأ في النظام

    // User Actions
    UserLogin = 50,             // تسجيل دخول المستخدم
    UserLogout = 51,            // تسجيل خروج المستخدم
    RecipeChange = 52,          // تغيير الوصفة
    SettingChange = 53,         // تغيير الإعدادات
}
public enum SeverityLevelEnum
{
    Info = 1,                   // معلومات عادية
    Warning = 2,                // تحذير
    Error = 3,                  // خطأ
    Critical = 4,               // خطير
    Fatal = 5                   // مميت
}
// Enum لتحديد نوع البيانات
public enum EventDataType
{
    None = 0,
    Pump = 1,
    Recipe = 2,
    Sensor = 3,
    System = 4
}
/// <summary>
/// Represents the quality of a sensor reading.
/// </summary>
public enum ReadingQuality
{
    /// <summary>
    /// High quality reading with no issues.
    /// </summary>
    Good = 1,

    /// <summary>
    /// Reading is acceptable but may have minor issues.
    /// </summary>
    Fair = 2,

    /// <summary>
    /// Reading has significant issues but is still usable.
    /// </summary>
    Poor = 3,

    /// <summary>
    /// Reading is unreliable and should not be used.
    /// </summary>
    Bad = 4,

    /// <summary>
    /// Reading quality is unknown.
    /// </summary>
    Unknown = 5
}