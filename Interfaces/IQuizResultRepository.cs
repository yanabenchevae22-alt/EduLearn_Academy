namespace EduLearn_Academy.Interfaces
{
    public interface IQuizResultRepository : IRepository<QuizResult>
    {
        Task<IEnumerable<QuizResult>> GetResultsByQuizIdAsync(int quizId);
    }
}
