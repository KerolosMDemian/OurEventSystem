using OurEventSystem.Models;
using OurEventSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using ClosedXML.Excel; 
using QRCoder;
using DocumentFormat.OpenXml.Spreadsheet;



public class GuestsController : Controller
{
    private readonly UserManager<ApplicationUser> _userMgr;
    private readonly IWebHostEnvironment _env;
    private readonly IEmailSender _emailSender;

    public GuestsController(UserManager<ApplicationUser> um, IWebHostEnvironment env, IEmailSender es)
    {
        _userMgr = um;
        _env = env;
        _emailSender = es;
    }
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult UploadExcel() => View();
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> UploadExcel(IFormFile file)
    {
        if (file == null || file.Length == 0) return View("Error");

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);

        using var workbook = new XLWorkbook(ms); // استخدام ClosedXML لقراءة الملف
        var worksheet = workbook.Worksheet(1);  // نستخدم الورقة الأولى
        var rows = worksheet.RowsUsed(); // استخدام هذه الطريقة للحصول على الصفوف

        foreach (var row in rows.Skip(1)) // نتخطى السطر الأول (الرؤوس)
        {
            string email = row.Cell(1).GetValue<string>();  // العمود الأول للبريد الإلكتروني
            string name = row.Cell(2).GetValue<string>();   // العمود الثاني للاسم

            // تجاهل السطر لو الاسم + الإيميل موجودين
            bool exists = await _userMgr.Users.AnyAsync(u => u.Email == email && u.FullName == name);
            if (exists) continue;

            string uniqueUserName = $"{name.Replace(" ", "")}_{Guid.NewGuid().ToString("N").Substring(0, 6)}";

            var user = new ApplicationUser
            {
                UserName = uniqueUserName,
                Email = email,
                FullName = name,
                QRToken = Guid.NewGuid().ToString("N")
            };

            var res = await _userMgr.CreateAsync(user);
            if (!res.Succeeded) continue;

            // اضمن وجود رول Guest
            if (!await _userMgr.IsInRoleAsync(user, "Guest"))
            {
                var rm = HttpContext.RequestServices.GetRequiredService<RoleManager<IdentityRole>>();
                if (!await rm.RoleExistsAsync("Guest"))
                    await rm.CreateAsync(new IdentityRole("Guest"));
                await _userMgr.AddToRoleAsync(user, "Guest");
            }

            // توليد QR
            string link = $"{Request.Scheme}://{Request.Host}/Guests/Scan/{user.QRToken}";
            byte[] qrImg = GenerateQrCode(link);

            // حفظ صورة QR (اختياري)
            var path = Path.Combine(_env.WebRootPath, "qrcodes", $"{user.Id}.png");
            System.IO.File.WriteAllBytes(path, qrImg);

            // إرسال الإيميل
            string body = $@"
                                <p>
                                    Dear <strong>{user.FullName}</strong>,<br><br>
                                    Thank you for registering for the upcoming event.<br><br>
                                    <strong>The event is scheduled for May 25, 2025.</strong><br><br>
                                    Your personal QR code has been generated to help you complete the check-in process. 
                                    <strong>Please present this QR code to the Usher upon your arrival.</strong><br><br>
                                    You can view your invitation by clicking the link below:<br><br>
                                    <a href='{link}' style='color:#1a73e8; text-decoration:none;'>View Your Invitation</a><br><br>
                                    We look forward to welcoming you.<br><br>
                                    Best regards,<br>
                                     Event Team<br><br>
                                    <small>If you received this message by mistake, please disregard it.</small>
                                </p>

                                <p dir='rtl'>
                                    مرحباً <strong>{user.FullName}</strong>,<br><br>
                                    نشكرك على تسجيلك للمشاركة في الفعالية القادمة.<br><br>
                                    <strong>تُقام الفعالية بتاريخ 25/5/2025.</strong><br><br>
                                    تم إنشاء رمز الاستجابة السريعة (QR) الخاص بك لتسهيل إجراءات تسجيل الوصول.
                                    <strong>يرجى تقديم هذا الرمز لموظف الاستقبال عند وصولك.</strong><br><br>
                                    يمكنك مشاهدة دعوتك من خلال الرابط التالي:<br><br>
                                    <a href='{link}' style='color:#1a73e8; text-decoration:none;'>عرض الدعوة</a><br><br>
                                    نتطلع إلى لقائك قريباً.<br><br>
                                    مع خالص التحية،<br>
                                    فريق الفعالية<br><br>
                                    <small>إذا وصلك هذا البريد عن طريق الخطأ، يرجى تجاهله.</small>
                                </p>
                                ";

            //$@"
            //                <p>
            //                     Dear <strong>{user.FullName}</strong>,<br><br>
            //                     We are delighted to have you registered for the event.<br><br>
            //                     <strong>The event will be held on May 25, 2025.</strong><br><br>
            //                     We have sent your personal QR code for you to use upon check-in. <strong>Kindly present this QR code to the receptionist</strong> when you arrive to complete your check-in.<br><br>
            //                     <a href='{link}'>👉[Click here to view your invitation]</a><br><br>
            //                     We look forward to welcoming you!<br><br>
            //                     Best regards,<br>
            //                     Our Event Team
            //                </p>

            //                <p dir='rtl'>
            //                     مرحبا <strong>{user.FullName}</strong>,<br><br>
            //                     نحن سعداء لتسجيلك معنا في هذه الفعالية.<br><br>
            //                     <strong>تُقام الفعالية بتاريخ 25/5/2025.</strong><br><br>
            //                     قمنا بإرسال رمز الاستجابة السريعة (QR) الخاص بك لاستخدامه عند الوصول.<strong><strong><strong>يرجى تقديم هذا الرمز إلى موظف الاستقبال</strong></strong></strong> عند وصولك لإتمام إجراءات تسجيل الوصول.<br><br>
            //                     <a href='{link}'>👈[اضغط هنا لمشاهدة دعوتك]</a><br><br>
            //                     نتطلع إلى استقبالكم!<br><br>
            //                     مع أطيب التحيات،<br>
            //                     فريق فعالية Our
            //                </p>

            //            ";
            await _emailSender.SendEmailAsync(user.Email, "Our Invitation", body, qrImg);
        }

        return RedirectToAction("UploadExcel");
    }
    

    private byte[] GenerateQrCode(string url)
    {
        using var gen = new QRCodeGenerator();
        using var data = gen.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        using var qrcode = new PngByteQRCode(data);
        return qrcode.GetGraphic(20);
    }

    
    [HttpGet("Guests/Scan/{token}")]
    public async Task<IActionResult> Scan(string token)
    {
        var guest = await _userMgr.Users.FirstOrDefaultAsync(u => u.QRToken == token);
        if (guest == null) return NotFound();
       
        return View("GuestInfo", guest);
    }
    [HttpPost]
    [Authorize(Roles = "Reception,Admin")]
    public async Task<IActionResult> MarkAttendance(string id)
    {
        var user = await _userMgr.FindByIdAsync(id);
        if (user == null) return NotFound();

        user.HasAttended = true;
        user.MarkedByUserId = _userMgr.GetUserId(User);

        await _userMgr.UpdateAsync(user);

        TempData["msg"] = "Attendance registration Has deone.";
        return RedirectToAction("Scan", new { token = user.QRToken });
    }
}
