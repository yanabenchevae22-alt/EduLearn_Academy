namespace EduLearn_Academy.Interfaces
{
    public interface IPromocodeRepository : IRepository<Promocode>
    {
        Task<Promocode?> GetByCodeAsync(string code);
        Task<IEnumerable<Promocode>> GetByUserIdAsync(int userId);
    }
}
