# NexusCore Seeding Troubleshooting Guide

## المشكلة / Problem

البيانات الأولية لا تُضاف لقاعدة البيانات عند تشغيل التطبيق.

## خطوات التشخيص / Diagnostic Steps

### 1. فحص Logs

```powershell
# فحص API logs
docker logs nexuscore-api -f

# فحص SQL Server logs
docker logs nexuscore-sqlserver -f

# فحص جميع الحاويات
docker-compose logs -f
```

### 2. فحص حالة الحاويات

```powershell
# حالة الحاويات
docker-compose ps

# فحص الصحة
curl http://localhost:5000/health
```

### 3. اختبار Seeding يدوياً

```bash
# اختبار seeding endpoint
curl -X POST http://localhost:5000/test-seeding
```

## الأسباب المحتملة / Possible Causes

### 1. البيانات موجودة بالفعل
إذا كانت قاعدة البيانات تحتوي على بيانات، سيتم تخطي seeding:

```
⚠️ Database already contains data. Skipping seeding.
```

**الحل / Solution:**
```powershell
# حذف البيانات وإعادة تشغيل
docker-compose down
docker volume rm nexuscore_sqlserver-data
docker-compose up -d
```

### 2. DatabaseInitializer لا يعمل
إذا لم تظهر رسائل seeding في logs:

**الحل / Solution:**
- تأكد من أن `DatabaseInitializer` مسجل في `Program.cs`
- تأكد من أن `DataSeeder` مسجل في `ConfigureServices.cs`

### 3. أخطاء في Entity Creation
إذا كانت هناك أخطاء في إنشاء entities:

**الحل / Solution:**
- راجع logs للأخطاء
- تأكد من أن جميع الحقول المطلوبة مُملأة

### 4. مشاكل في الاتصال بقاعدة البيانات
إذا لم تستطع الاتصال بقاعدة البيانات:

**الحل / Solution:**
```powershell
# اختبار الاتصال
docker exec -it nexuscore-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "Aboobeida123@@@" -Q "SELECT 1"
```

## خطوات الإصلاح / Fix Steps

### الخطوة 1: إعادة تشغيل كامل

```powershell
# إيقاف وحذف كل شيء
docker-compose down -v
docker system prune -f

# إعادة تشغيل
docker-compose up -d

# انتظار SQL Server
Start-Sleep -Seconds 60
```

### الخطوة 2: فحص Logs

```powershell
# مراقبة logs
docker logs nexuscore-api -f
```

**رسائل متوقعة / Expected Messages:**
```
🔧 Starting database initialization...
📝 Applying database migrations...
✅ Database migrations applied successfully
🌱 Starting database seeding...
✅ DataSeeder service found successfully
🚀 Starting database seeding process...
🔍 Checking if data already exists...
✅ Database is empty, proceeding with seeding...
🏢 Seeding Companies...
✅ Companies seeded successfully.
🏭 Seeding Branches...
✅ Branches seeded successfully.
⚙️ Seeding Machine Types...
✅ Machine Types seeded successfully.
🤖 Seeding Machines...
✅ Machines seeded successfully.
📡 Seeding Sensors...
✅ Sensors seeded successfully.
📋 Seeding Recipes...
✅ Recipes seeded successfully.
🎉 Database seeding completed successfully!
```

### الخطوة 3: اختبار البيانات

```sql
-- الاتصال بقاعدة البيانات
docker exec -it nexuscore-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "Aboobeida123@@@"

-- فحص البيانات
USE NexusCoreDb;
SELECT COUNT(*) FROM Companies;
SELECT COUNT(*) FROM Branches;
SELECT COUNT(*) FROM MachineTypes;
SELECT COUNT(*) FROM Machines;
SELECT COUNT(*) FROM Sensors;
SELECT COUNT(*) FROM Recipes;
GO
```

### الخطوة 4: اختبار Seeding يدوياً

```bash
# اختبار endpoint
curl -X POST http://localhost:5000/test-seeding
```

## إذا لم يعمل Seeding

### 1. فحص Service Registration

تأكد من أن الخدمات مسجلة بشكل صحيح:

```csharp
// في Program.cs
builder.Services.AddHostedService<NexusCore.Infrastructure.Data.DatabaseInitializer>();

// في ConfigureServices.cs
services.AddScoped<DataSeeder>();
```

### 2. فحص DatabaseInitializer

تأكد من أن `DatabaseInitializer` يستدعي `DataSeeder`:

```csharp
// في DatabaseInitializer.cs
var dataSeeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
await dataSeeder.SeedAsync();
```

### 3. فحص DataSeeder

تأكد من أن `DataSeeder` يستخدم constructors صحيحة:

```csharp
// MachineType يجب أن يستخدم constructor كامل
new MachineType(
    "Ice Cream Machine", 
    "Industrial ice cream production machine",
    "NexusCore",                    // Manufacturer
    "ICM-2000-Pro",                // ModelSeries
    5000.00m,                      // MaxPowerCapacity
    "220-240V",                    // VoltageRange
    "50-60Hz",                     // FrequencyRange
    2500.00m,                      // Weight
    "200x150x180cm",               // Dimensions
    "Emergency stop, Safety covers, Temperature sensors", // SafetyFeatures
    "Daily cleaning, Weekly maintenance check"            // MaintenanceRequirements
)
```

## اختبار سريع / Quick Test

```powershell
# 1. إعادة تشغيل
.\docker-reset-and-seed.ps1

# 2. فحص logs
docker logs nexuscore-api --tail 50

# 3. اختبار seeding
curl -X POST http://localhost:5000/test-seeding

# 4. فحص البيانات
docker exec -it nexuscore-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "Aboobeida123@@@" -Q "USE NexusCoreDb; SELECT COUNT(*) FROM Companies;"
```

## رسائل الخطأ الشائعة / Common Error Messages

### 1. "Cannot insert the value NULL into column"
**المشكلة / Problem:** حقل مطلوب لا يحتوي على قيمة
**الحل / Solution:** تأكد من أن constructor يملأ جميع الحقول المطلوبة

### 2. "Database already contains data. Skipping seeding"
**المشكلة / Problem:** البيانات موجودة بالفعل
**الحل / Solution:** حذف البيانات وإعادة تشغيل

### 3. "DataSeeder service not found"
**المشكلة / Problem:** DataSeeder غير مسجل في DI
**الحل / Solution:** تأكد من `services.AddScoped<DataSeeder>()`

### 4. "Error during database seeding"
**المشكلة / Problem:** خطأ في عملية seeding
**الحل / Solution:** راجع logs للأخطاء التفصيلية

## الدعم / Support

إذا استمرت المشكلة:
1. شارك logs كاملة
2. شارك رسائل الخطأ
3. تأكد من أن Docker يعمل
4. تأكد من أن جميع الملفات محدثة

---

**تم إنشاء هذا الدليل بواسطة NexusCore AI Assistant** 🚀

