using System.Collections.Generic;

public static class WorkoutAccess
{
    private static readonly HashSet<string> PremiumWorkouts = new HashSet<string>
    {
        "Box",
        "Crossfit",
        "Yoga"
    };

    public static bool IsPremium(string workoutName)
    {
        return !string.IsNullOrWhiteSpace(workoutName) && PremiumWorkouts.Contains(workoutName);
    }
}
