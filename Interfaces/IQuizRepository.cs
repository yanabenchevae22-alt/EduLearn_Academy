namespace EduLearn_Academy.Interfaces
{
    public interface IQuizRepository : IRepository<Quiz>
    {
        Task<IEnumerable<Quiz>> GetQuizzesByModuleIdAsync(int moduleId);
    }
}
