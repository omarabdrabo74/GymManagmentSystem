using System.Net;

namespace GymManagmentSystem.MailHelpers
{
    public static class EmailTemplates
    {
        public static string ResetPassword(string username, string resetlink)
        {
            var name=WebUtility.HtmlEncode(username);
            return $"""
        <div style="background:#f5f7fb;padding:32px 0;font-family:Segoe UI,Arial,sans-serif">
            <div style="max-width:520px;margin:auto;background:#ffffff;border:1px solid #e3e8f0;border-radius:8px;overflow:hidden">
                <div style="background:#132849;padding:22px 28px;color:#ffffff;font-size:20px;font-weight:700">GymManagement</div>
                <div style="padding:28px">
                    <h2 style="margin:0 0 10px;color:#1e3a6b;font-size:22px">Reset your password</h2>
                    <p style="color:#3a4660;line-height:1.6;margin:0 0 22px">Hi {username}, we got a request to reset your password.</p>
                    <a href="{resetlink}" style="display:inline-block;background:#1e3a6b;color:#ffffff;text-decoration:none;padding:12px 20px;border-radius:6px;font-weight:600">Reset Password</a>
                    <p style="color:#68748c;font-size:13px;line-height:1.6;margin:22px 0 0">This link works for a limited time. If you didn't request this, you can safely ignore this email.</p>
                </div>
            </div>
        </div>
        """;
        }
    }
}
