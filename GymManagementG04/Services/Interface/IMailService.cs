using GymManagementG04.EmailHelprs;

namespace GymManagementG04.Services.Interface
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email);
    }
}
