using System.Net.Http;
using FypProject.Database;
using FypProject.Database.Tables;
using FypProject.Hubs;
using FypProject.Models;
using FypProject.Repositories.IRepository;
using FypProject.Repositories.Repository;
using FypProject.Utility.ApplicationProgrammingInterface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using static FypProject.BackgroundServices.UserPollingService;

namespace FypProject.Controllers
{
    public class EmployeeMonitoringController : Controller
    {

        private readonly IHubContext<FaceTerminalHub> _hubContext;
        private readonly IEmergencySystemSetup _emergencySystem;
        private readonly IBuildingAreaSetup _buildingAreaSetup;
        private readonly INotificationSetup _notificationSetup;
        private readonly IUserSetup _userSetup;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ProjectContext _context;
        private readonly ShemsEntity _shemsEntity;

        public EmployeeMonitoringController(IHubContext<FaceTerminalHub> hubContext,
            ProjectContext projectContext,
            IHttpClientFactory httpClientFactory,
            IOptions<ShemsEntity> shemsEntity)
        {
            _hubContext = hubContext;
            _context = projectContext;
            _buildingAreaSetup = new BuildingAreaSetup(projectContext);
            _emergencySystem = new EmergencySystemSetup(projectContext);
            _userSetup = new UserSetup(projectContext);
            _httpClientFactory = httpClientFactory;
            _shemsEntity = shemsEntity.Value;
            _notificationSetup = new NotificationSetup(projectContext);
        }

        [HttpGet]
        public async Task<IActionResult> UserDeviceInteraction(CancellationToken cancellationToken)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var request = new HttpRequestMessage(HttpMethod.Get, _shemsEntity.GetAllUserLogsTimeWise);
                request.Headers.Add("key", _shemsEntity.Key);
                Notifications notify;

                var response = await httpClient.SendAsync(request, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<GetAllUserLogsTimeWiseRoot>(cancellationToken: cancellationToken);

                    if (result?.data?.Any() == true)
                    {
                        List<User> users = _context.tblusers.Where(m=>m.status == true).AsNoTracking().ToList();

                        result.data.ForEach(x =>
                        {
                            var row = users.FirstOrDefault(m => m.E_IdCard == x.employeeCode);
                            if (row != null)
                            {
                                x.userImage = row.UserImage;
                                x.mode = row.Mode;
                            }
                        });

                        List<BuildingAreaDTO> areaList = new List<BuildingAreaDTO>();
                        var resultData = result.data[0];
                        areaList = _buildingAreaSetup.GetBuildingAreas(null).list;
                        if (areaList.Any())
                        {
                            var userTrack = areaList.Where(x => x.DeviceName == resultData.deviceId).FirstOrDefault();
                            
                            if (userTrack is not null && resultData is not null)
                            {
                                var userIdData = _userSetup.GetUsers(null, resultData.employeeCode, null).list.FirstOrDefault();
                                if (userIdData != null)
                                {
                                    long userId = userIdData.userID;

                                    EmployeeTracking employeeTracking = new EmployeeTracking();
                                    employeeTracking.Entry_VerficationID = 1;
                                    employeeTracking.userID = userId;
                                    employeeTracking.DeviceName = userTrack.DeviceName;

                                    if (userTrack.BuildingAreaId == 1) //Entrance
                                    {
                                        _emergencySystem.RecordPersonEntrance(employeeTracking);
                                        await _hubContext.Clients.All.SendAsync("RecordPersonEntrance", userIdData);

                                        var data = new
                                        {
                                            e_Name = userIdData.E_Name,
                                            buildingAreaPoint = "Entrance",
                                            timestamp = DateTime.UtcNow,
                                            avatarUrl = userIdData.UserImage
                                        };

                                        await _hubContext.Clients.All.SendAsync("NotifyMe", data);

                                        notify = new Notifications
                                        {
                                            Title = "Entrance Recorded",
                                            Body = $"{userIdData.E_Name} - ({userIdData.E_IdCard}) is detected at Entrance point successfuly!",
                                            from_userID = userIdData.userID
                                        };
                                        _notificationSetup.AddNotification(notify);

                                    }
                                    else
                                    {
                                        //Exit || IndoorPositioning
                                        EmployeePositioningDTO employeePositioning = new EmployeePositioningDTO();
                                        employeePositioning.DeviceName = userTrack.DeviceName;
                                        employeePositioning.Exit_VerficationID = 1;
                                        employeePositioning.userID = userId;
                                        _emergencySystem.IndoorPersonTracking(employeePositioning);
                                    }

                                    if (userTrack.BuildingAreaId == 2 || userTrack.BuildingAreaId == 4)
                                    {
                                        await _hubContext.Clients.All.SendAsync("UserExit", userIdData);

                                        string buildingPoint = "";
                                        if (userTrack.BuildingAreaId == 2)
                                        {
                                            buildingPoint = "Exit";

                                            notify = new Notifications
                                            {
                                                Title = "Exit Recorded",
                                                Body = $"{userIdData.E_Name} - ({userIdData.E_IdCard}) is detected at Exit point successfuly!",
                                                from_userID = userIdData.userID
                                            };
                                        }
                                        else
                                        {
                                            notify = new Notifications
                                            {
                                                Title = "Exit Recorded",
                                                Body = $"{userIdData.E_Name} - ({userIdData.E_IdCard}) is detected at Assembly point successfuly!",
                                                from_userID = userIdData.userID
                                            };
                                            buildingPoint = "Assembly";
                                        }

                                        _notificationSetup.AddNotification(notify);

                                        var data = new
                                        {
                                            e_Name = userIdData.E_Name,
                                            buildingAreaPoint = buildingPoint,
                                            timestamp = DateTime.UtcNow,
                                            avatarUrl = userIdData.UserImage
                                        };

                                        await _hubContext.Clients.All.SendAsync("NotifyMe", data);
                                    }

                                    int employeeEntrance = _emergencySystem.RatioOfEntranceTodayPeople(1).list.Count();
                                    int otherEntrance = _emergencySystem.RatioOfEntranceTodayPeople(3).list.Count();
                                    int employeeExit = _emergencySystem.RatioOfExitTodayPeople(1).list.Count();
                                    int otherExit = _emergencySystem.RatioOfExitTodayPeople(3).list.Count();


                                    var details = new
                                    {
                                        assembly1 = new { employees = employeeEntrance, others = otherEntrance },
                                        assembly2 = new { employees = 0, others = 0 },
                                        assembly3 = new { employees = employeeExit, others = otherExit },
                                    };

                                    await _hubContext.Clients.All.SendAsync("PieChartRatio", details);
                                }
                            }

                        }
                        //await _hubContext.Clients.All.SendAsync("ReceiveNewUsers", result.data, cancellationToken: cancellationToken);
                        //_logger.LogInformation($"Notified clients about {result.data.Count} new users");

                        return Ok(result.data);
                    }
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error polling for new users");
                return StatusCode(500, "An error occurred while polling user logs");
            }
        }
    }
}
