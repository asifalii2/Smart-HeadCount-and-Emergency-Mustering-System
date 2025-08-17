using System.Net.Http;
using FypProject.Database;
using FypProject.Database.Tables;
using FypProject.Hubs;
using FypProject.Utility.ApplicationProgrammingInterface;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FypProject.BackgroundServices
{
    public class UserPollingService : BackgroundService
    {
        private readonly IHubContext<FaceTerminalHub> _hubContext;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<UserPollingService> _logger;
        private readonly ShemsEntity _shemsEntity;

        public UserPollingService(
            IHttpClientFactory httpClientFactory,
            IOptions<ShemsEntity> shemsEntity)
        {
            _httpClientFactory = httpClientFactory;
            _shemsEntity = shemsEntity.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var httpClient = _httpClientFactory.CreateClient();
                        var response = await httpClient.GetAsync(_shemsEntity.UserDeviceInteraction, stoppingToken);

                        if (!response.IsSuccessStatusCode)
                        {
                            _logger.LogWarning($"Failed to poll user logs. Status code: {response.StatusCode}");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error polling for new users");
                    }

                    await Task.Delay(2000, stoppingToken); // Poll every 2 seconds
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError("Background service failed to start");
            }
        }

        //private class ApiResponse
        //{
        //    public int code { get; set; }
        //    public string message { get; set; }
        //    public List<User> details { get; set; }
        //}

        public class GetAllUserLogsTimeWiseObj
        {
            public string deviceId { get; set; }
            public string employeeCode { get; set; }
            public string employeeName { get; set; }
            public string logType { get; set; }
            public string status { get; set; }
            public string userImage { get; set; }
            public DateTime time { get; set; }
            public string mode { get; set; }
        }

        public class GetAllUserLogsTimeWiseRoot
        {
            public int statusCode { get; set; }
            public object message { get; set; }
            public List<GetAllUserLogsTimeWiseObj> data { get; set; }
            public object permissions { get; set; }
        }

    }
}
