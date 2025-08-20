using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexusCore.Core.Entities;
using NexusCore.Core.MTI;

namespace NexusCore.Infrastructure.Data.Mappings;

/// <summary>
/// إعداد Entity Framework Core لكيان MTIMachine.
/// </summary>
public class MTIMachineConfiguration : IEntityTypeConfiguration<MTIMachine>
{
    /// <summary>
    /// إعداد تخطيط قاعدة البيانات لكيان MTIMachine.
    /// </summary>
    /// <param name="builder">منشئ إعداد الكيان.</param>
    public void Configure(EntityTypeBuilder<MTIMachine> builder)
    {
        // تخطيط الجدول
        builder.ToTable("MTIMachines");

        // المفتاح الأساسي
        builder.HasKey(m => m.Id);

        // معرف الآلة الفريد
        builder.Property(m => m.MachineId)
               .IsRequired()
               .HasMaxLength(100)
               .HasComment("معرف الآلة الفريد مثل ESP32_TEMP_CONTROL_001");

        // فهرس فريد على معرف الآلة
        builder.HasIndex(m => m.MachineId)
               .IsUnique()
               .HasDatabaseName("IX_MTIMachines_MachineId");

        // اسم الآلة
        builder.Property(m => m.MachineName)
               .IsRequired()
               .HasMaxLength(200)
               .HasComment("اسم الآلة المعروض");

        // الوصف
        builder.Property(m => m.Description)
               .HasMaxLength(500)
               .HasComment("وصف الآلة");

        // الموقع
        builder.Property(m => m.Location)
               .HasMaxLength(200)
               .HasComment("موقع الآلة");

        // نوع الاتصال
        builder.Property(m => m.ConnectionType)
               .IsRequired()
               .HasConversion<int>()
               .HasComment("نوع الاتصال: 0=TcpIp, 1=Serial, 2=Usb");

        // تفاصيل الاتصال
        builder.Property(m => m.ConnectionDetails)
               .IsRequired()
               .HasMaxLength(1000)
               .HasComment("تفاصيل الاتصال بتنسيق نصي");

        // حالة الآلة
        builder.Property(m => m.Status)
               .IsRequired()
               .HasConversion<int>()
               .HasDefaultValue(MTIMachineStatus.Registered)
               .HasComment("حالة الآلة: 0=Registered, 1=Connected, 2=Disconnected, 3=Error, 4=Maintenance, 5=Offline");

        // هل الآلة نشطة
        builder.Property(m => m.IsActive)
               .IsRequired()
               .HasDefaultValue(true)
               .HasComment("هل الآلة نشطة في النظام");

        // تاريخ التسجيل
        builder.Property(m => m.RegisteredAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()")
               .HasComment("تاريخ تسجيل الآلة في النظام");

        // من قام بالتسجيل
        builder.Property(m => m.RegisteredBy)
               .IsRequired()
               .HasMaxLength(100)
               .HasDefaultValue("النظام")
               .HasComment("من قام بتسجيل الآلة");

        // تاريخ آخر اتصال
        builder.Property(m => m.LastConnectedAt)
               .HasComment("تاريخ آخر اتصال ناجح");

        // تاريخ آخر قطع اتصال
        builder.Property(m => m.LastDisconnectedAt)
               .HasComment("تاريخ آخر قطع اتصال");

        // عدد مرات الاتصال
        builder.Property(m => m.ConnectionCount)
               .IsRequired()
               .HasDefaultValue(0)
               .HasComment("عدد مرات الاتصال الناجح");

        // إجمالي وقت التشغيل
        builder.Property(m => m.TotalUptimeMinutes)
               .IsRequired()
               .HasDefaultValue(0L)
               .HasComment("إجمالي وقت التشغيل بالدقائق");

        // آخر رسالة خطأ
        builder.Property(m => m.LastErrorMessage)
               .HasMaxLength(1000)
               .HasComment("آخر رسالة خطأ");

        // تاريخ آخر خطأ
        builder.Property(m => m.LastErrorAt)
               .HasComment("تاريخ آخر خطأ");

        // إصدار البرنامج الثابت
        builder.Property(m => m.FirmwareVersion)
               .HasMaxLength(50)
               .HasComment("إصدار البرنامج الثابت للآلة");

        // معلومات إضافية
        builder.Property(m => m.AdditionalInfo)
               .HasColumnType("nvarchar(max)")
               .HasComment("معلومات إضافية بتنسيق JSON");

        // خصائص الكيان الأساسي
        builder.Property(m => m.CreatedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()")
               .HasComment("تاريخ الإنشاء");

        builder.Property(m => m.LastModifiedAt)
               .IsRequired()
               .HasDefaultValueSql("GETUTCDATE()")
               .HasComment("تاريخ آخر تعديل");

        // فهارس للأداء
        builder.HasIndex(m => m.Status)
               .HasDatabaseName("IX_MTIMachines_Status");

        builder.HasIndex(m => m.IsActive)
               .HasDatabaseName("IX_MTIMachines_IsActive");

        builder.HasIndex(m => m.RegisteredAt)
               .HasDatabaseName("IX_MTIMachines_RegisteredAt");

        builder.HasIndex(m => m.LastConnectedAt)
               .HasDatabaseName("IX_MTIMachines_LastConnectedAt");
    }
}
