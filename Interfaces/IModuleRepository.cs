using System.Reflection;

namespace EduLearn_Academy.Interfaces
{
    public interface IModuleRepository : IRepository<Module>
    {
        Task<IEnumerable<Module>> GetModulesByCourseIdAsync(int courseId);
    }
}
