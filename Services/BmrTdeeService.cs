using System;

public static class BmrTdeeService
{
    private const double ActivityFactor = 1.2;

    /// <summary>
    /// Calculates BMR (Mifflin-St Jeor) and TDEE for the given body metrics.
    /// Returns false when any of the values is not a positive number.
    /// </summary>
    public static bool TryCalculateBmrTdee(double weight, double height, int age, out double bmr, out double tdee)
    {
        bmr = 0;
        tdee = 0;

        if (weight <= 0 || height <= 0 || age <= 0)
        {
            return false;
        }

        // Mifflin-St Jeor: BMR = 10 * weight + 6.25 * height - 5 * age + 5
        bmr = 10 * weight + 6.25 * height - 5 * age + 5;
        tdee = bmr * ActivityFactor;

        return true;
    }
}
