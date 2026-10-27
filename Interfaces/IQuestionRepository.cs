namespace EduLearn_Academy.Interfaces
{
    public interface IQuestionRepository : IRepository<Question>
    {
        Task<IEnumerable<Question>> GetQuestionsByQuizIdAsync(int quizId);
    }
}
