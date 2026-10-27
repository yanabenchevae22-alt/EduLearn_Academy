namespace EduLearn_Academy.Interfaces
{
    public interface ICourseRepository : IRepository<Course>
    {
        Task<IEnumerable<Course>> GetActiveCoursesAsync();
    }
}
