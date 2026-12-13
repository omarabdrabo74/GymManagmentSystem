using GymManagmentSystem.MailHelpers;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email);
    }
}
