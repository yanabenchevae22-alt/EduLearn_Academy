namespace EduLearn_Academy.Interfaces
{
    public interface IEnrollmentRepository : IRepository<Enrollment>
    {
        Task<IEnumerable<Enrollment>> GetByUserIdAsync(int userId);
    }
}
