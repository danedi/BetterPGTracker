using Microsoft.EntityFrameworkCore;
using PGBackend.Models;
using System.Text.Json.Serialization;

namespace PGBackend.Services
{
    public class APIScanService : BackgroundService
    {
        private readonly ILogger<APIScanService> logger_;
        private IHttpClientFactory httpClientFactory_;
        private DateTime nextListScanDue_;
        private IDbContextFactory<GymDbContext> dbContextFactory_;
        private readonly IConfiguration configuration_;
        private string? bearerToken_;
        private DateTimeOffset bearerTokenExpiresAt_;

        public APIScanService(ILogger<APIScanService> logger, IHttpClientFactory httpClientFactory, IDbContextFactory<GymDbContext> dbContextFactory, IConfiguration configuration)
        {
            logger_ = logger;
            httpClientFactory_ = httpClientFactory;
            nextListScanDue_ = DateTime.UtcNow;
            dbContextFactory_ = dbContextFactory;
            configuration_ = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            try
            {
                await ScanLoop(cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // App is shutting down; stop scanning quietly.
                logger_.LogInformation("Cancellation Requested - Gym attendance scanning stopped");
            }
        }

        private async Task ScanLoop(CancellationToken cancellationToken)
        {
            GymListResponse[]? listOfGyms = null;
            while (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(10000, cancellationToken);

                // NTD : Need to consider the case where the list of gyms is empty, and thus need to wait until we can get a valid list of gyms from the API.
                while (DateTime.UtcNow > nextListScanDue_ || listOfGyms is null)
                {
                    await Task.Delay(5000, cancellationToken);
                    logger_.LogInformation("Getting list of gyms");
                    listOfGyms = await GetListOfGyms(cancellationToken);
                    nextListScanDue_ = DateTime.UtcNow.AddDays(1);
                }

                foreach (var gym in listOfGyms)
                {
                    AttendanceResponse? attendanceResponse = await GetAttendance(gym.Id, cancellationToken);
                    if (attendanceResponse is null)
                        break;

                    var entry = new GymAttendanceEntry {
                        GymId = gym.Id,
                        GymName = gym.Name,
                        LastRefreshed = attendanceResponse.LastRefreshed,
                        TotalPeopleInClasses = attendanceResponse.TotalPeopleInClasses,
                        TotalPeopleInGym = attendanceResponse.TotalPeopleInGym
                    };

                    logger_.LogInformation($"Current attendance for {gym.Name}: {attendanceResponse.TotalPeopleInGym}");

                    await SaveEntry(entry, cancellationToken);

                    // Wait to avoid hitting API rate limits
                    await Task.Delay(1000, cancellationToken);
                }
            }
        }

        /// <summary>
        /// Saves one reading. A failure is logged and that reading is dropped, so scanning carries on.
        /// </summary>
        private async Task SaveEntry(GymAttendanceEntry entry, CancellationToken cancellationToken)
        {
            try
            {
                // A new context each time, so a reading that failed isn't retried along with the next one.
                using var dbContext = await dbContextFactory_.CreateDbContextAsync(cancellationToken);
                dbContext.GymAttendanceEntries.Add(entry);
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception e) when (!cancellationToken.IsCancellationRequested)
            {
                logger_.LogError(e, "Could not save attendance for {GymName} (id {GymId})", entry.GymName, entry.GymId);
            }
        }

        private async Task<string> GetBearerToken(CancellationToken cancellationToken)
        {
            if (bearerToken_ is not null && DateTimeOffset.UtcNow < bearerTokenExpiresAt_.AddMinutes(-1))
                return bearerToken_;

            string username = configuration_["Email"]
                ?? throw new InvalidOperationException("Email is not configured.");
            string password = configuration_["Password"]
                ?? throw new InvalidOperationException("Password is not configured.");

            HttpClient httpClient = httpClientFactory_.CreateClient();
            using var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "password",
                ["username"] = username,
                ["password"] = password,
                ["scope"] = "pgcapi",
                ["client_id"] = "ro.client"
            });

            using var response = await httpClient.PostAsync("https://auth.puregym.com/connect/token", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            TokenResponse tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken)
                ?? throw new InvalidOperationException("The token endpoint returned an empty response.");

            bearerToken_ = tokenResponse.AccessToken;
            bearerTokenExpiresAt_ = DateTimeOffset.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
            return bearerToken_;
        }

        private async Task<AttendanceResponse?> GetAttendance(int gymID, CancellationToken cancellationToken)
        {
            string url = $"https://capi.puregym.com/api/v2/gymSessions/gym?gymId={gymID}";
            HttpClient httpClient = httpClientFactory_.CreateClient();

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("Authorization", $"Bearer {await GetBearerToken(cancellationToken)}");

                var response = await httpClient.SendAsync(request, cancellationToken);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<AttendanceResponse>(cancellationToken);
            }
            catch (Exception e) when (!cancellationToken.IsCancellationRequested)
            {
                logger_.LogError($"{DateTimeOffset.UtcNow} - Could not GET attendance details");
                logger_.LogError(e.Message.ToString());
                return null;
            }
        }

        private async Task<GymListResponse[]?> GetListOfGyms(CancellationToken cancellationToken)
        {
            string url = $"https://capi.puregym.com/api/v2/gyms/";
            HttpClient httpClient = httpClientFactory_.CreateClient();

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("Authorization", $"Bearer {await GetBearerToken(cancellationToken)}");

                var response = await httpClient.SendAsync(request, cancellationToken);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<GymListResponse[]>(cancellationToken);
            }
            catch (Exception e) when (!cancellationToken.IsCancellationRequested)
            {
                logger_.LogError($"{DateTimeOffset.UtcNow} - Could not GET list of gyms");
                logger_.LogError(e.Message.ToString());
                return null;
            }
        }

        private sealed record TokenResponse(
            [property: JsonPropertyName("access_token")] string AccessToken,
            [property: JsonPropertyName("expires_in")] int ExpiresIn);
    }
}
