namespace EduLearn_Academy.Interfaces
{
    public interface ILessonRepository : IRepository<Lesson>
    {
        Task<IEnumerable<Lesson>> GetLessonsByCourseIdAsync(int courseId);
    }
}
