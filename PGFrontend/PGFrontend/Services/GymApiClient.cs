using System.Net;
using PGFrontend.Models;

namespace PGFrontend.Services
{
    /// <summary>Calls the PGBackend API. The base address is set from the "PGBackend:BaseUrl" setting.</summary>
    public sealed class GymApiClient
    {
        private readonly HttpClient httpClient_;

        public GymApiClient(HttpClient httpClient)
        {
            httpClient_ = httpClient;
        }

        public async Task<IReadOnlyList<Gym>> GetGymsAsync(CancellationToken cancellationToken = default)
        {
            return await httpClient_.GetFromJsonAsync<List<Gym>>("api/gyms", cancellationToken) ?? [];
        }

        /// <summary>
        /// Gets the readings for the UK day <paramref name="date"/>.
        /// Returns an empty list when the API has no data for that day (it responds 404).
        /// </summary>
        public Task<IReadOnlyList<AttendanceEntry>> GetDayAsync(int gymId, DateOnly date, CancellationToken cancellationToken = default)
            => GetEntriesAsync($"api/gyms/{gymId}/day?date={date:yyyy-MM-dd}", cancellationToken);

        /// <summary>
        /// Gets the readings for the 7 UK days starting at <paramref name="weekStart"/>.
        /// Returns an empty list when the API has no data for that week (it responds 404).
        /// </summary>
        public Task<IReadOnlyList<AttendanceEntry>> GetWeekAsync(int gymId, DateOnly weekStart, CancellationToken cancellationToken = default)
            => GetEntriesAsync($"api/gyms/{gymId}/week?weekStart={weekStart:yyyy-MM-dd}", cancellationToken);

        private async Task<IReadOnlyList<AttendanceEntry>> GetEntriesAsync(string url, CancellationToken cancellationToken)
        {
            using var response = await httpClient_.GetAsync(url, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return [];

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<AttendanceEntry>>(cancellationToken) ?? [];
        }
    }
}
