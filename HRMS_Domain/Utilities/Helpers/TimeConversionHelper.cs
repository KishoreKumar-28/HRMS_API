using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.Helpers
{
    public static class TimeConversionHelper
    {
        /// <summary>
        /// Convert total minutes to HH.mm decimal representation used in DB/UI (e.g., 450 -> 7.50 -> returned as 7.50m)
        /// Note: here "HH.mm" means hours.minutes where minutes are 00..59 stored as decimal fraction with two digits.
        /// </summary>
        public static decimal MinutesToDecimalHHmm(decimal totalMinutes)
        {
            if (totalMinutes <= 0) return 0m;
            var hours = (int)(totalMinutes / 60m);
            var minutes = (int)(decimal.Remainder(totalMinutes, 60m));
            if (minutes < 0) minutes = 0;
            // Format as hours + minutes/100 (7h30m -> 7.30)
            decimal formatted = hours + (minutes / 100m);
            return Math.Round(formatted, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Convert decimal HH.mm stored value (either 7.30 or 7.5 style) to total minutes.
        /// Supports two common encodings:
        /// - if value < 24 => decimal hours (e.g., 7.5 means 7.5 hours = 7h30m = 450 minutes)
        /// - if value >= 24 => HHmm numeric format encoded as integer (e.g., 930 -> 9:30)
        /// This mirrors existing repository helper logic but returns minutes.
        /// </summary>
        public static decimal DecimalHHmmToMinutes(decimal value)
        {
            if (value <= 0) return 0m;

            // If value < 24 -> decimal hours (e.g., 7.5)
            if (value < 24m)
            {
                // treat as decimal hours: hours = floor(value), fractional hours -> minutes = (value - hours)*60
                var hours = Math.Floor(value);
                var fractional = value - hours;
                var minutesFromFraction = Math.Round(fractional * 60m, 0, MidpointRounding.AwayFromZero);
                return (decimal)hours * 60m + minutesFromFraction;
            }

            // Otherwise treat as HHmm integer-ish (e.g., 930 -> 9h30m)
            var iv = (int)Math.Round(value);
            var hh = iv / 100;
            var mm = iv % 100;
            return hh * 60m + mm;
        }
        /// <summary>
        /// Convert a UTC DateTime to Local DateTime (Kind=Local).
        /// If dt.Kind is Local, returns dt as-is.
        /// If Unspecified, assumes it's local and returns with Local kind.
        /// </summary>
        public static DateTime ToLocal(DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Local) return dt;
            if (dt.Kind == DateTimeKind.Unspecified)
            {
                // treat unspecified as local (Option A)
                return DateTime.SpecifyKind(dt, DateTimeKind.Local);
            }
            return dt.ToLocalTime();
        }

        /// <summary>
        /// Convert a Local DateTime -> UTC (Kind=Utc).
        /// Used before saving timestamps to DB.
        /// </summary>
        public static DateTime ToUtcFromLocal(DateTime local)
        {
            if (local.Kind == DateTimeKind.Utc) return local;
            if (local.Kind == DateTimeKind.Unspecified)
                local = DateTime.SpecifyKind(local, DateTimeKind.Local);
            return local.ToUniversalTime();
        }

        /// <summary>
        /// Make a DateTime value from DateOnly + TimeOnly and mark as Local.
        /// </summary>
        public static DateTime CombineLocal(DateOnly date, TimeSpan time)
        {
            var t = new TimeOnly(time.Hours, time.Minutes, time.Seconds);

            return DateTime.SpecifyKind(date.ToDateTime(t), DateTimeKind.Local);
        }

        public static DateTime CombineUtc(DateOnly date, TimeSpan time)
        {
            var t = new TimeOnly(time.Hours, time.Minutes, time.Seconds);
            var local = date.ToDateTime(t);
            return DateTime.SpecifyKind(local, DateTimeKind.Local).ToUniversalTime();
        }

        /// <summary>
        /// Convert TimeOnly/TimeSpan that represent shift start/end (which are local)
        /// into UTC for DB queries (i.e. used to generate UTC window bounds).
        /// </summary>
        public static DateTime LocalToUtc(DateTime localDateTime)
        {
            return ToUtcFromLocal(localDateTime);
        }

        /// <summary>
        /// Convert minutes (decimal) to readable HH:mm string.
        /// </summary>
        public static string MinutesToHHmmString(decimal totalMinutes)
        {
            if (totalMinutes <= 0) return "00:00";
            var h = (int)(totalMinutes / 60);
            var m = (int)(totalMinutes % 60);
            return $"{h:D2}:{m:D2}";
        }
    }
}
