using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace CommerceShop.Infrastructure
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendRegistrationOtpAsync(
            string email,
            string fullName,
            string otp,
            CancellationToken cancellationToken = default)
        {
            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    _configuration["EmailSettings:SenderName"],
                    _configuration["EmailSettings:SenderEmail"]));

            message.To.Add(
                MailboxAddress.Parse(email));

            message.Subject = "Email Verification Code";

            message.Body = new TextPart("html")
            {
                Text = $"""
                <div style="font-family:Arial;direction:rtl">
                    <h2>تأكيد البريد الإلكتروني</h2>

                    <p>مرحباً {fullName}</p>

                    <p>
                        استخدم الكود التالي لتأكيد البريد الإلكتروني:
                    </p>

                    <h1 style="letter-spacing:8px">
                        {otp}
                    </h1>

                    <p>
                        الكود صالح لمدة 10 دقائق.
                    </p>

                    <p>
                        إذا لم تطلب إنشاء حساب، تجاهل هذه الرسالة.
                    </p>
                </div>
                """
            };

            using var smtp = new SmtpClient();
            try 
            { 
                // الاتصال بخادم جيميل SMTP باستخدام المنفذ 587 مع تشفير TLS لحماية اتصال البريد الإلكتروني
                await smtp.ConnectAsync(
                    "smtp.gmail.com",
                    587,
                    SecureSocketOptions.StartTls,
                    cancellationToken);

                // تسجيل الدخول إلى حساب جيميل باستخدام البريد الإلكتروني وكلمة مرور التطبيق App Password للتحقق من صلاحية الإرسال
                await smtp.AuthenticateAsync(
                    _configuration["EmailSettings:SenderEmail"],
                    _configuration["EmailSettings:AppPassword"],
                    cancellationToken);

                // إرسال رسالة البريد الإلكتروني التي تم تجهيزها مسبقاً إلى العميل
                await smtp.SendAsync(
                    message,
                    cancellationToken);

                // إنهاء اتصال SMTP بشكل آمن وإغلاق الاتصال مع خادم جيميل بعد انتهاء عملية الإرسال
                await smtp.DisconnectAsync(
                    true,
                    cancellationToken);
            } 
            catch (System.Net.Sockets.SocketException)
            { 
                throw new Exception("لا يوجد اتصال بالإنترنت. يرجى التحقق من اتصال الإنترنت والمحاولة مرة أخرى.");
            }
            catch (MailKit.Security.AuthenticationException) 
            { 
                throw new Exception("تعذر الاتصال بخدمة البريد الإلكتروني. يرجى المحاولة مرة أخرى.");
            } 
            catch (Exception)
            { 
                throw new Exception("حدث خطأ أثناء إرسال كود التحقق. يرجى المحاولة مرة أخرى.");
            }

        }
    }
}
