# NexusCore Docker Database Seeding Guide

## نظرة عامة / Overview

This guide explains how to apply seed data to your NexusCore Docker database. There are two methods available:

1. **Automatic C# Seeding** (Recommended) - Uses the `DataSeeder` class
2. **SQL Script Seeding** - Uses the `seed-data.sql` file

## الطريقة الأولى: التلقائية C# Seeding (الأفضل)

### المميزات:
- ✅ يتم تشغيلها تلقائياً عند بدء التطبيق
- ✅ تستخدم C# entities مع validation
- ✅ تتحقق من وجود البيانات قبل الإضافة
- ✅ تدعم logging و error handling

### كيفية العمل:
1. `DatabaseInitializer` يقوم بتطبيق migrations
2. ثم يقوم بتشغيل `DataSeeder.SeedAsync()`
3. يتم إضافة البيانات الأساسية:
   - Companies (الشركات)
   - Branches (الفروع)
   - Machine Types (أنواع الآلات)
   - Machines (الآلات)
   - Sensors (أجهزة الاستشعار)
   - Recipes (الوصفات)

### البيانات المضافة:
- **Company**: NexusCore Industries
- **Branch**: Main Production Facility
- **Machine Types**: Ice Cream, Frozen Yogurt, Sorbet machines
- **Machine**: ICM-001 (Ice Cream Machine)
- **Sensors**: Temperature, Pedal, Cover, Emergency Stop sensors
- **Recipes**: Classic Vanilla, Chocolate, Strawberry ice cream

## الطريقة الثانية: SQL Script Seeding

### المميزات:
- ✅ سريعة وفعالة
- ✅ يمكن تعديلها بسهولة
- ✅ تدعم SQL queries معقدة

### الملفات:
- `docker/seed-data.sql` - يحتوي على بيانات البداية
- `docker-reset-and-seed.ps1` - PowerShell script لإعادة تعيين Docker

## كيفية التطبيق / How to Apply

### 1. إعادة تشغيل Docker مع البيانات الجديدة:

```powershell
# تشغيل PowerShell script
.\docker-reset-and-seed.ps1
```

### 2. أو يدوياً:

```powershell
# إيقاف الحاويات
docker-compose down

# حذف البيانات القديمة
docker volume rm nexuscore_sqlserver-data
docker volume rm nexuscore_rabbitmq-data

# إعادة تشغيل
docker-compose up -d

# انتظار SQL Server
Start-Sleep -Seconds 30

# تطبيق البيانات
docker exec -i nexuscore-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "Aboobeida123@@@" -i /tmp/seed-data.sql
```

### 3. فحص البيانات:

```sql
-- الاتصال بقاعدة البيانات
docker exec -it nexuscore-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "Aboobeida123@@@"

-- فحص البيانات
USE NexusCoreDb;
SELECT * FROM Companies;
SELECT * FROM Branches;
SELECT * FROM MachineTypes;
SELECT * FROM Machines;
SELECT * FROM Sensors;
SELECT * FROM Recipes;
GO
```

## مراقبة العملية / Monitoring

### فحص Logs:

```powershell
# فحص API logs
docker logs nexuscore-api -f

# فحص SQL Server logs
docker logs nexuscore-sqlserver -f

# فحص جميع الحاويات
docker-compose logs -f
```

### فحص الحالة:

```powershell
# حالة الحاويات
docker-compose ps

# فحص الصحة
curl http://localhost:5000/health
```

## استكشاف الأخطاء / Troubleshooting

### مشاكل شائعة:

1. **SQL Server لا يستجيب**:
   ```powershell
   # انتظار أطول
   Start-Sleep -Seconds 60
   ```

2. **خطأ في الاتصال**:
   ```powershell
   # فحص الحاويات
   docker-compose ps
   docker logs nexuscore-sqlserver
   ```

3. **بيانات مكررة**:
   - البيانات تتحقق من الوجود قبل الإضافة
   - يمكن حذف البيانات يدوياً إذا لزم الأمر

### إعادة تعيين كاملة:

```powershell
# إيقاف وحذف كل شيء
docker-compose down -v
docker system prune -f

# إعادة تشغيل
docker-compose up -d
```

## تخصيص البيانات / Customizing Data

### تعديل C# Seeding:
1. افتح `src/Infrastructure/NexusCore.Infrastructure/Data/DataSeeder.cs`
2. عدل البيانات في methods المختلفة
3. أعد بناء التطبيق

### تعديل SQL Seeding:
1. افتح `docker/seed-data.sql`
2. عدل INSERT statements
3. أعد تشغيل Docker

## ملاحظات مهمة / Important Notes

- ✅ البيانات تُضاف فقط إذا لم تكن موجودة
- ✅ يتم استخدام factory methods للـ entities
- ✅ جميع البيانات تحتوي على timestamps صحيحة
- ✅ تدعم Arabic text في التعليقات
- ✅ يمكن إضافة المزيد من البيانات بسهولة

## الدعم / Support

إذا واجهت أي مشاكل:
1. راجع logs أولاً
2. تأكد من أن Docker يعمل
3. تحقق من connection strings
4. راجع health checks

---

**تم إنشاء هذا الدليل بواسطة NexusCore AI Assistant** 🚀

