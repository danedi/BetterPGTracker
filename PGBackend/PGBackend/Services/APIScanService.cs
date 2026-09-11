using Microsoft.AspNetCore.Mvc.Rendering;
using PGBackend.Models;
using System.Text.Json;

namespace PGBackend.Services
{
    public class APIScanService : BackgroundService
    {
        private readonly ILogger<APIScanService> logger_;
        private IHttpClientFactory httpClientFactory_;
        private DateTime nextListScanDue_;

        public APIScanService(ILogger<APIScanService> logger, IHttpClientFactory httpClientFactory)
        {
            logger_ = logger;
            httpClientFactory_ = httpClientFactory;
            nextListScanDue_ = DateTime.UtcNow;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            GymListResponse[]? listOfGyms = null;
            while (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(10000);

                while (DateTime.UtcNow > nextListScanDue_ || listOfGyms is null)
                {
                    await Task.Delay(5000);
                    logger_.LogInformation("Getting list of gyms");
                    listOfGyms = await GetListOfGyms();
                    nextListScanDue_ = DateTime.UtcNow.AddDays(1);
                }

                foreach (var gym in listOfGyms)
                {
                    AttendanceResponse? attendanceResponse = await GetAttendance(gym.Id);
                    if (attendanceResponse is null)
                        break;

                    logger_.LogInformation($"Current attendance for {gym.Name}: {attendanceResponse.TotalPeopleInGym}");
                    await Task.Delay(1000);
                }
            }
        }

        private async Task<AttendanceResponse?> GetAttendance(int gymID)
        {
            string url = $"https://capi.puregym.com/api/v2/gymSessions/gym?gymId={gymID}";
            HttpClient httpClient = httpClientFactory_.CreateClient();

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("Authorization", "Bearer eyJhbGciOiJSUzI1NiIsImtpZCI6IkI3RUU4NDUzNkIzODU5OUFENTY5QTFBQ0RGMUY1RUM3NzZCNTk3MDYiLCJ4NXQiOiJ0LTZFVTJzNFdaclZhYUdzM3g5ZXgzYTFsd1kiLCJ0eXAiOiJhdCtqd3QifQ.eyJpc3MiOiJodHRwczovL2F1dGgucHVyZWd5bS5jb20iLCJuYmYiOjE3ODYzMjA2ODYsImlhdCI6MTc4NjMyMDY4NiwiZXhwIjoxNzkxNTA0NzA2LCJhdWQiOlsicGdjYXBpIiwicGZ1czpwZ2NhcGk6cHJvZCIsInVzYTpwZ2NhcGk6cHJvZCIsInBnbmE6cGdjYXBpOnByb2QiLCJwZ3NhOnBnY2FwaTpwcm9kIiwiYWhtZTpwZ2NhcGk6cHJvZCIsIm1lOnBnY2FwaTpwcm9kIiwicGd1azpwZ2NhcGk6cHJvZCIsInBnZXU6cGdjYXBpOnByb2QiLCJldTpwZ2NhcGk6cHJvZCIsInVrOnBnY2FwaTpwcm9kIiwidWFlOnBnY2FwaTpwcm9kIiwidXJuOnBnY2FwaSIsInBmdXM6cGdjYXBpOnByb2R1Y3Rpb24iLCJ1c2E6cGdjYXBpOnByb2R1Y3Rpb24iLCJwZ25hOnBnY2FwaTpwcm9kdWN0aW9uIiwicGdzYTpwZ2NhcGk6cHJvZHVjdGlvbiIsImFobWU6cGdjYXBpOnByb2R1Y3Rpb24iLCJtZTpwZ2NhcGk6cHJvZHVjdGlvbiIsInBndWs6cGdjYXBpOnByb2R1Y3Rpb24iLCJwZ2V1OnBnY2FwaTpwcm9kdWN0aW9uIiwiZXU6cGdjYXBpOnByb2R1Y3Rpb24iLCJ1azpwZ2NhcGk6cHJvZHVjdGlvbiIsInVhZTpwZ2NhcGk6cHJvZHVjdGlvbiIsImh0dHBzOi8vYXV0aC5wdXJlZ3ltLmNvbS9yZXNvdXJjZXMiXSwic2NvcGUiOlsicGdjYXBpIl0sImFtciI6WyJwd2QiXSwiY2xpZW50X2lkIjoicm8uY2xpZW50Iiwic3ViIjoiNHAzNDY3MzMiLCJhdXRoX3RpbWUiOjE3ODYzMjA3MDYsImlkcCI6ImxvY2FsIiwiZXh0ZXJuYWxfbWVtYmVyX2lkIjoiNzI2MTY2NSIsImVtYWlsIjoidGFsYXMuZGFuQHByb3Rvbm1haWwuY29tIiwiZ2l2ZW5fbmFtZSI6IkRhbmllbCIsImZhbWlseV9uYW1lIjoiVGFsYXMiLCJjb21wb3VuZF9tZW1iZXJfaWQiOiI0cDM0NjczMyIsIm5hbWUiOiJEYW5pZWwgVGFsYXMiLCJqdGkiOiJFMDdBN0VGNjFFM0UyOUY0RTlGMDg4RDBBODU3MjczOSJ9.vrI3DR3JoeZtSggqUgI_dhFgMClcpyjniq4PSi2oVarriiBNjVBwSVV8Ziex1ifKBooGHa50NF8KINqZXibJX3jortFxwhkLkjIB4F2xvLPirGv4d7_OwILBYd3sLTLz5SNgbwrU8bW-shyVDDKJBFwzdqHq9ybJJYSS_kmdF3m0mOe3Pt_DeZREYVbgvefCbroYG_wJDDQyh1J6DN9noskZp3KpL-mhV4iYOC0njjW1BTDzgzPuSgafO2n6cMV6F5YD_dE6k4fmxfNhCFpKE28ypnKXjjJMstqBypXstWU0h4t5W1RGNoLKyhFmzSnOHIeu6c1Y5Uf9Lz3xwx72ww");

                var response = await httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<AttendanceResponse>();
            }
            catch (Exception e)
            {
                logger_.LogError($"{DateTimeOffset.UtcNow} - Could not GET attendance details");
                logger_.LogError(e.Message.ToString());
                return null;
            }
        }

        private async Task<GymListResponse[]?> GetListOfGyms()
        {
            string url = $"https://capi.puregym.com/api/v2/gyms/";
            HttpClient httpClient = httpClientFactory_.CreateClient();

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("Authorization", "Bearer eyJhbGciOiJSUzI1NiIsImtpZCI6IkI3RUU4NDUzNkIzODU5OUFENTY5QTFBQ0RGMUY1RUM3NzZCNTk3MDYiLCJ4NXQiOiJ0LTZFVTJzNFdaclZhYUdzM3g5ZXgzYTFsd1kiLCJ0eXAiOiJhdCtqd3QifQ.eyJpc3MiOiJodHRwczovL2F1dGgucHVyZWd5bS5jb20iLCJuYmYiOjE3ODYzMjA2ODYsImlhdCI6MTc4NjMyMDY4NiwiZXhwIjoxNzkxNTA0NzA2LCJhdWQiOlsicGdjYXBpIiwicGZ1czpwZ2NhcGk6cHJvZCIsInVzYTpwZ2NhcGk6cHJvZCIsInBnbmE6cGdjYXBpOnByb2QiLCJwZ3NhOnBnY2FwaTpwcm9kIiwiYWhtZTpwZ2NhcGk6cHJvZCIsIm1lOnBnY2FwaTpwcm9kIiwicGd1azpwZ2NhcGk6cHJvZCIsInBnZXU6cGdjYXBpOnByb2QiLCJldTpwZ2NhcGk6cHJvZCIsInVrOnBnY2FwaTpwcm9kIiwidWFlOnBnY2FwaTpwcm9kIiwidXJuOnBnY2FwaSIsInBmdXM6cGdjYXBpOnByb2R1Y3Rpb24iLCJ1c2E6cGdjYXBpOnByb2R1Y3Rpb24iLCJwZ25hOnBnY2FwaTpwcm9kdWN0aW9uIiwicGdzYTpwZ2NhcGk6cHJvZHVjdGlvbiIsImFobWU6cGdjYXBpOnByb2R1Y3Rpb24iLCJtZTpwZ2NhcGk6cHJvZHVjdGlvbiIsInBndWs6cGdjYXBpOnByb2R1Y3Rpb24iLCJwZ2V1OnBnY2FwaTpwcm9kdWN0aW9uIiwiZXU6cGdjYXBpOnByb2R1Y3Rpb24iLCJ1azpwZ2NhcGk6cHJvZHVjdGlvbiIsInVhZTpwZ2NhcGk6cHJvZHVjdGlvbiIsImh0dHBzOi8vYXV0aC5wdXJlZ3ltLmNvbS9yZXNvdXJjZXMiXSwic2NvcGUiOlsicGdjYXBpIl0sImFtciI6WyJwd2QiXSwiY2xpZW50X2lkIjoicm8uY2xpZW50Iiwic3ViIjoiNHAzNDY3MzMiLCJhdXRoX3RpbWUiOjE3ODYzMjA3MDYsImlkcCI6ImxvY2FsIiwiZXh0ZXJuYWxfbWVtYmVyX2lkIjoiNzI2MTY2NSIsImVtYWlsIjoidGFsYXMuZGFuQHByb3Rvbm1haWwuY29tIiwiZ2l2ZW5fbmFtZSI6IkRhbmllbCIsImZhbWlseV9uYW1lIjoiVGFsYXMiLCJjb21wb3VuZF9tZW1iZXJfaWQiOiI0cDM0NjczMyIsIm5hbWUiOiJEYW5pZWwgVGFsYXMiLCJqdGkiOiJFMDdBN0VGNjFFM0UyOUY0RTlGMDg4RDBBODU3MjczOSJ9.vrI3DR3JoeZtSggqUgI_dhFgMClcpyjniq4PSi2oVarriiBNjVBwSVV8Ziex1ifKBooGHa50NF8KINqZXibJX3jortFxwhkLkjIB4F2xvLPirGv4d7_OwILBYd3sLTLz5SNgbwrU8bW-shyVDDKJBFwzdqHq9ybJJYSS_kmdF3m0mOe3Pt_DeZREYVbgvefCbroYG_wJDDQyh1J6DN9noskZp3KpL-mhV4iYOC0njjW1BTDzgzPuSgafO2n6cMV6F5YD_dE6k4fmxfNhCFpKE28ypnKXjjJMstqBypXstWU0h4t5W1RGNoLKyhFmzSnOHIeu6c1Y5Uf9Lz3xwx72ww");

                var response = await httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<GymListResponse[]>();
            }
            catch (Exception e)
            {
                logger_.LogError($"{DateTimeOffset.UtcNow} - Could not GET list of gyms");
                logger_.LogError(e.Message.ToString());
                return null;
            }
        }
    }
}
