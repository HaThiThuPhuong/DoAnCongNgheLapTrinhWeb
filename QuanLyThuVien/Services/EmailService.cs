using MailKit.Net.Smtp;
using MimeKit;
using System.Threading.Tasks;

namespace QuanLyThuVien.Services
{
    public class EmailService
    {
        public async Task SendReminderEmail(string toEmail, string readerName, string bookName, DateTime dueDate)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse("your-email@gmail.com"));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = "Thông báo gần đến hạn trả sách";

            var body = $@"
                Chào {readerName},<br><br>
                Bạn đã mượn sách: <strong>{bookName}</strong><br>
                Hạn trả sách là: <strong>{dueDate:dd/MM/yyyy}</strong><br><br>
                Vui lòng trả đúng hạn để tránh bị phạt!<br><br>
                Trân trọng,<br>Thư viện";

            email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = body };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("your-email@gmail.com", "your-app-password"); // Dùng App Password
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
