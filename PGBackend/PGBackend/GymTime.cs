namespace PGBackend
{
    /// <summary>
    /// Days and weeks in the API are UK calendar days (the gyms are all in the UK), while readings
    /// are stored in UTC. This converts UK dates into the UTC instants that bound them.
    /// </summary>
    public static class GymTime
    {
        public static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

        /// <summary>The UTC instant at which <paramref name="date"/> begins in the UK (midnight UK time).</summary>
        public static DateTime StartOfDayUtc(DateOnly date)
            => TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(TimeOnly.MinValue), Zone);
    }
}
