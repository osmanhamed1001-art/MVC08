using System.Net;

namespace GymManagementG04.EmailHelprs
{
    public static class EmailTemplates
    {
        public static string ResetPassword (string userName ,string resetlink)
        {
            var name=WebUtility.HtmlEncode (userName);

            return $"""
                <div style="background:#f5f7fb;padding:32px 0;font-family:Segoe UI,Arial,sans-serif">
                  <div style="max-width:520px;margin:auto;background:#ffffff;border:1px solid #e3e8f0;border-radius:12px;overflow:hidden">
                    <div style="background:#132849;padding:22px 28px;color:#ffffff;font-size:20px;font-weight:600">Gym Management</div>
                    <div style="padding:28px">
                      <h2 style="margin:0 0 10px;color:#1e3a6b;font-size:22px">Reset your password</h2>
                      <p style="color:#3a4660;line-height:1.6;margin:0 0 22px">Hi {name}, we got a request to reset your password. Click the button below to choose a new one.</p>
                      <a href="{resetlink}" style="display:inline-block;background:#1e3a6b;color:#ffffff;text-decoration:none;padding:12px 24px;border-radius:8px">Reset password</a>
                      <p style="color:#68748c;font-size:13px;line-height:1.6;margin:22px 0 0">This link works for a limited time. If you didn't ask for this, you can ignore this email.</p>
                    </div>
                  </div>
                </div>
                """;
        }
    }
}
