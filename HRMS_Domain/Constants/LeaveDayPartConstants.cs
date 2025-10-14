namespace HRMS_Domain.Constants
{
    public class LeaveDayPartConstants
    {
        public const int FirstHalf = 1;
        public const int SecondHalf = 2;
        public const int FullDay = 3;

        /// <summary>
        /// Gets the number of leave days for the given part.
        /// </summary>
        public static decimal GetLeaveValue(int dayPart)
        {
            return dayPart switch
            {
                FirstHalf => 0.5m,
                SecondHalf => 0.5m,
                FullDay => 1.0m,
                _ => throw new ArgumentOutOfRangeException(nameof(dayPart), "Invalid Leave Day Part")
            };
        }

        // Implements a method to get display text for the leave day part
        public static string ToDisplayText(int? dayPart)
        {
            return dayPart switch
            {
                FirstHalf => "First Half",
                SecondHalf => "Second Half",
                FullDay => "Full Day",
                _ => "Unknown"
            };
        }
    }
}
