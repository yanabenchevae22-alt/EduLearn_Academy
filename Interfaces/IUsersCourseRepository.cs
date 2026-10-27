namespace EduLearn_Academy.Interfaces
{
    public interface IUsersCourseRepository
    {
        Task AddUserToCourseAsync(int userId, int courseId);
        Task RemoveUserFromCourseAsync(int userId, int courseId);
        Task<IEnumerable<int>> GetCourseIdsByUserIdAsync(int userId);
        Task<IEnumerable<int>> GetUserIdsByCourseIdAsync(int courseId);
    }
}
