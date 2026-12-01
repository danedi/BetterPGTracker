namespace PGFrontend
{
    /// <summary>
    /// The gyms are all in the UK, so attendance is shown in UK time whatever the server's or the
    /// viewer's time zone (cloud servers usually run on UTC). Readings arrive from the API in UTC.
    /// </summary>
    public static class GymTime
    {
        public static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

        /// <summary>The current UK date.</summary>
        public static DateOnly Today => DateOnly.FromDateTime(ToUk(DateTime.UtcNow));

        /// <summary>Converts a UTC time to UK time.</summary>
        public static DateTime ToUk(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(utc, Zone);

        /// <summary>
        /// The UTC instant of a UK date and clock time. The time must exist in the UK on that date
        /// (01:00-02:00 is skipped on the day the clocks go forward).
        /// </summary>
        public static DateTime ToUtc(DateOnly date, TimeOnly time)
            => TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(time), Zone);

        /// <summary>The UTC instant at which <paramref name="date"/> begins in the UK (midnight UK time).</summary>
        public static DateTime StartOfDayUtc(DateOnly date) => ToUtc(date, TimeOnly.MinValue);
    }
}
