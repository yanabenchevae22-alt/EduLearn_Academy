public static class QuizService
{
    public const int MinPassingPercent = 60;

    /// <summary>
    /// Score of a quiz in percent: earned points out of total points.
    /// </summary>
    public static int CalculateScorePercent(int earnedPoints, int totalPoints)
    {
        if (totalPoints <= 0)
        {
            return 0;
        }

        return (int)Math.Round(100.0 * earnedPoints / totalPoints);
    }

    /// <summary>
    /// A quiz is passed when the earned percentage is at least MinPassingPercent.
    /// </summary>
    public static bool IsQuizPassed(int earnedPoints, int totalPoints)
    {
        return CalculateScorePercent(earnedPoints, totalPoints) >= MinPassingPercent;
    }
}
