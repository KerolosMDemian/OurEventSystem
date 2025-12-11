# OurEventSystem | Event Management System

**OurEventSystem** is an event management system that automatically sends email invitations, includes a QR Code check-in system for attendees, and provides user management (Admin, Receptionists, Guests).

---

## 📝 Features

- User authentication (Admin / Receptionist / Guest)  
- Automatic email invitations  
- QR Code generation for each attendee  
- Attendee check-in using QR Scanner  
- Admin dashboard to manage users  

---

## ⚙️ Project Requirements

- .NET 9.0 SDK  
- SQL Server / SQLite / PostgreSQL (optional, depending on your configuration)  

---

## 🔧 How to Run

1. Open the project in Visual Studio or VS Code.  
2. Make sure .NET 9.0 SDK is installed.  
3. Perform **Clean & Rebuild Solution** to ensure no errors.  
4. If using EF Core Migrations:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```
5. Run the project:
   ```bash
   dotnet run
   ```
6. Open your browser at:
   ```
   https://localhost:5001
   ```
7. Log in with the Admin account created on first run (Seed Admin).

---

## ⚠️ Important Notes

- You can modify users and roles as needed.  
- The project database can be created locally using EF Core Migrations.  
- Build files and local files like `bin/` and `obj/` should be ignored when uploading to GitHub.

---

## 📦 Project Structure

- `Migrations/` → EF Core Migration files  
- `Models/` → Data models like ApplicationUser  
- `Controllers/` → Handles users, check-ins, QR Codes  
- `Views/` → Razor pages  
- `wwwroot/qrcodes/` → Generated QR Code images  

---

## 💻 Contact

For any issues or questions, please open an Issue on GitHub.
# OurEventSystem | نظام إدارة الفعاليات

**OurEventSystem** هو نظام لإدارة الفعاليات يسمح بإرسال دعوات تلقائية بالبريد الإلكتروني، مع نظام تسجيل وصول باستخدام QR Code للمشاركين، وإدارة المستخدمين (Admin وReceptionists وGuests).

---

## 📝 المميزات

- تسجيل دخول المستخدمين (Admin / Receptionist / Guest)  
- إرسال دعوات بالبريد الإلكتروني تلقائيًا  
- توليد QR Code لكل مشارك  
- تسجيل حضور المشاركين باستخدام QR Scanner  
- لوحة تحكم Admin لإدارة المستخدمين  

---

## ⚙️ متطلبات المشروع

- .NET 9.0 SDK  
- SQL Server / SQLite / PostgreSQL (اختياري حسب إعداداتك)  

---

## 🔧 طريقة تشغيل المشروع

1. افتح المشروع في Visual Studio أو VS Code.  
2. تأكد من تثبيت .NET 9.0 SDK.  
3. قم بعمل **Clean & Rebuild Solution** للتأكد من أن كل شيء يعمل بدون Errors.  
4. إذا كنت تستخدم Entity Framework Migrations:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```
5. شغل المشروع:
   ```bash
   dotnet run
   ```
6. افتح المتصفح على:
   ```
   https://localhost:5001
   ```
7. سجل دخولك باستخدام حساب Admin الذي تم عمله عند أول تشغيل (Seed Admin).

---

## ⚠️ ملاحظات هامة

- يمكنك تعديل بيانات المستخدمين أو الأدوار حسب الحاجة.  
- أي قاعدة بيانات تستخدمها للمشروع يمكن إنشاؤها محليًا باستخدام Migrations.  
- أي ملفات build أو ملفات محلية مثل `bin/` و`obj/` يجب تجاهلها عند رفع المشروع على GitHub.  

---

## 📦 بنية المشروع

- `Migrations/` → ملفات EF Core Migration  
- `Models/` → نماذج البيانات مثل ApplicationUser  
- `Controllers/` → التحكم بالمستخدمين، تسجيل الوصول، QR Codes  
- `Views/` → صفحات المشروع Razor  
- `wwwroot/qrcodes/` → صور QR Code المولدة  

---

## 💻 تواصل

لو فيه أي مشاكل أو استفسارات، ابعتلي Issue على GitHub.
