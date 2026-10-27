namespace EduLearn_Academy.Interfaces
{
    public interface ICertificateRepository : IRepository<Certificate>
    {
        Task<IEnumerable<Certificate>> GetByUserIdAsync(int userId);
    }
}
