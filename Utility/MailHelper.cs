using MailKit.Net.Smtp;
using MimeKit;

namespace Hospital_Management_System.Utility
{
    // Email Helper
    internal class MailHelper
    {
        public void sendWelcomeMail(string name, string email, string id, string password)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Hospital Management System", "wisemanmihir@gmail.com"));
            message.To.Add(new MailboxAddress("Recipient", email));
            message.Subject = "Welcome to Hospital Management System - " + name;

            string htmlBody = $@"
    <!DOCTYPE html>
    <html lang='en'>
    <head>
        <meta charset='UTF-8'>
        <meta name='viewport' content='width=device-width, initial-scale=1.0'>
        <title>Welcome to Hospital Management System</title>
        <style>
            body {{
                font-family: 'Arial', sans-serif;
                line-height: 1.6;
                margin: 0;
                padding: 0;
                background-color: #f4f4f4;
            }}
            .container {{
                max-width: 600px;
                margin: 20px auto;
                background-color: #ffffff;
                border-radius: 10px;
                box-shadow: 0 0 20px rgba(0,0,0,0.1);
                overflow: hidden;
            }}
            .header {{
                background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                color: white;
                padding: 30px 20px;
                text-align: center;
            }}
            .header h1 {{
                margin: 0;
                font-size: 28px;
                font-weight: 300;
            }}
            .header .icon {{
                font-size: 48px;
                margin-bottom: 10px;
            }}
            .content {{
                padding: 40px 30px;
            }}
            .welcome-text {{
                font-size: 18px;
                color: #333;
                margin-bottom: 30px;
                text-align: center;
            }}
            .credentials-box {{
                background-color: #f8f9fa;
                border: 2px solid #e9ecef;
                border-radius: 8px;
                padding: 25px;
                margin: 25px 0;
                text-align: center;
            }}
            .credentials-box h3 {{
                color: #495057;
                margin-bottom: 20px;
                font-size: 20px;
            }}
            .credential-item {{
                display: inline-block;
                background-color: #667eea;
                color: white;
                padding: 12px 20px;
                margin: 8px;
                border-radius: 25px;
                font-weight: bold;
                font-size: 16px;
                min-width: 120px;
            }}
            .instructions {{
                background-color: #e3f2fd;
                border-left: 4px solid #2196f3;
                padding: 20px;
                margin: 25px 0;
            }}
            .instructions h4 {{
                color: #1976d2;
                margin-bottom: 10px;
            }}
            .instructions ul {{
                margin: 10px 0;
                padding-left: 20px;
            }}
            .instructions li {{
                margin: 8px 0;
                color: #424242;
            }}
            .footer {{
                background-color: #f8f9fa;
                padding: 20px;
                text-align: center;
                border-top: 1px solid #e9ecef;
            }}
            .footer p {{
                margin: 5px 0;
                color: #6c757d;
                font-size: 14px;
            }}
            .security-note {{
                background-color: #fff3cd;
                border: 1px solid #ffeaa7;
                border-radius: 6px;
                padding: 15px;
                margin: 20px 0;
            }}
            .security-note strong {{
                color: #856404;
            }}
        </style>
    </head>
    <body>
        <div class='container'>
            <div class='header'>
                <div class='icon'>🏥</div>
                <h1>Hospital Management System</h1>
                <p>Welcome to Our Healthcare Community</p>
            </div>
            
            <div class='content'>
                <div class='welcome-text'>
                    <strong>Dear {name},</strong><br><br>
                    Welcome to our Hospital Management System! We're excited to have you as part of our healthcare community.
                </div>
                
                <div class='credentials-box'>
                    <h3>🔐 Your Login Credentials</h3>
                    <div class='credential-item'>
                        <strong>User ID:</strong> {id}
                    </div>
                    <div class='credential-item'>
                        <strong>Password:</strong> {password}
                    </div>
                </div>
                
                <div class='instructions'>
                    <h4>📋 Getting Started:</h4>
                    <ul>
                        <li>Use the credentials above to log into the system</li>
                        <li>Update your profile information after first login</li>
                        <li>Familiarize yourself with the dashboard features</li>
                        <li>Contact support if you need assistance</li>
                    </ul>
                </div>
                
                <div class='security-note'>
                    <strong>🛡️ Security Reminder:</strong> Please change your password after your first login and keep your credentials secure. Never share your login information with others.
                </div>
            </div>
            
            <div class='footer'>
                <p><strong>Hospital Management System</strong></p>
                <p>📧 Support: support@hospital.com | 📞 Phone: +1-234-567-8900</p>
                <p>© 2025 Hospital Management System. All rights reserved.</p>
            </div>
        </div>
    </body>
    </html>";

            message.Body = new TextPart("html")
            {
                Text = htmlBody
            };

            using (var client = new SmtpClient())
            {
                client.Connect("smtp.gmail.com", 587, false);
                client.Authenticate("wisemanmihir@gmail.com", "quix argm ygku ufkz");
                client.Send(message);
                client.Disconnect(true);
            }
        }

    }
}
