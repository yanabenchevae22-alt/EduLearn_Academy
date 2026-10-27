namespace EduLearn_Academy.Interfaces
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<IEnumerable<Review>> GetReviewsByUserIdAsync(int userId);
    }
}
