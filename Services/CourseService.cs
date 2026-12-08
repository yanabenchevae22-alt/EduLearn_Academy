public static class CourseService
{
    /// <summary>
    /// Calculates the progress in percent: completed items out of total items.
    /// </summary>
    public static int CalculateProgressPercent(int totalItems, int completedItems)
    {
        if (totalItems <= 0)
        {
            return 0;
        }

        return (int)Math.Round(100.0 * completedItems / totalItems);
    }

    /// <summary>
    /// Progress of a course in percent: the share of lessons that already started.
    /// </summary>
    public static int GetCourseProgressPercent(Course course)
    {
        int total = course.Lessons.Count;
        if (total == 0)
        {
            return 0;
        }

        DateTime now = DateTime.Now;
        int started = course.Lessons.Count(lesson => lesson.Start <= now);

        return CalculateProgressPercent(total, started);
    }
}
