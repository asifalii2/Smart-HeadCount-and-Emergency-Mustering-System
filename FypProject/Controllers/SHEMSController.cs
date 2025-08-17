using System;
using System.Text.Json;
using FypProject.Database;
using FypProject.Database.Tables;
using FypProject.Hubs;
using FypProject.Models;
using FypProject.Repositories.IRepository;
using FypProject.Repositories.Repository;
using FypProject.Utility.ApplicationProgrammingInterface;
using FypProject.Utility.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NuGet.Common;

namespace FypProject.Controllers
{
    public class SHEMSController : Controller
    {
        private readonly ShemsEntity _shemsEntity;
        private readonly ProjectContext _context;
        private readonly IBuildingAreaSetup _buildingArea;
        private readonly IUserSetup _userSetup;
        private readonly IEmergencySystemSetup _emergencySetup;
        private readonly INotificationSetup _notificationSetup;


        private readonly IHubContext<FaceTerminalHub> _hubContext;

        public SHEMSController(
            IOptions<ShemsEntity> shemsEntity,
            ProjectContext context,
            IHubContext<FaceTerminalHub> hubContext)
        {
            _shemsEntity = shemsEntity.Value;
            _context = context;
            _hubContext = hubContext;
            _buildingArea = new BuildingAreaSetup(context);
            _userSetup = new UserSetup(context);
            _emergencySetup = new EmergencySystemSetup(context);
            _notificationSetup = new NotificationSetup(context);
        }

        #region NotificationSetup
        [HttpGet]
        public JsonResult FetchNotifications()
        {
            var notifications = _notificationSetup.GetNotifications().list;
            //foreach (var notification in notifications)
            //{
            //    notification.strDate = notification.NotifyTime.ToShortDateString();
            //}
            return Json(notifications);
        }
        #endregion

        #region Device Setup
        public ActionResult Devices()
        {
            List<Devices> list = new List<Devices>();
            list =  _buildingArea.GetRegisteredDevices(null).list;
            return View(list);
        }

        public ActionResult AddDevice()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddDevice(Devices device)
        {
            if (device is not null)
            {
                var data = _buildingArea.RegisterDevice(device);
                if (data.status != ActionStatus.Success)
                {
                    return View(device);
                }
            }

            return RedirectToAction("Devices");
        }


        public ActionResult EditDevice(string id)
        {
            Devices obj = new Devices();

            if (int.TryParse(id, out int deviceId))
            {
                obj = _buildingArea.GetRegisteredDevices(deviceId).list.FirstOrDefault();
                return View(obj);
            }
            else
            {
                // message
            }

            return RedirectToAction("Devices");
        }

        [HttpPost]
        public ActionResult EditDevice(Devices device)
        {
            Devices obj = new Devices();

            var response = _buildingArea.EditDevice(device);
            if (response.status != ActionStatus.Success)
            {
                return View(device);
            }
            return RedirectToAction("Devices");
        }

        public ActionResult DeleteDevice()
        {
            return RedirectToAction("Devices");
        }
        #endregion


        [HttpGet]
        public JsonResult GetPieChartRatio()
        {
            int employeeEntrance = _emergencySetup.RatioOfEntranceTodayPeople(1).list.Count();
            int otherEntrance = _emergencySetup.RatioOfEntranceTodayPeople(3).list.Count();
            int employeeExit = _emergencySetup.RatioOfExitTodayPeople(1).list.Count();
            int otherExit = _emergencySetup.RatioOfExitTodayPeople(3).list.Count();

            var details = new
            {
                assembly1 = new { employees = employeeEntrance, others = otherEntrance },
                assembly2 = new { employees = 0, others = 0 },
                assembly3 = new { employees = employeeExit, others = otherExit },
            };

            return Json(details);
        }

        // GET: SHEMS
        public ActionResult Dashboard()
        {
            SummaryDTO obj = new SummaryDTO();

            obj.detailsDTO = new List<ProtocolDetailsDTO>();
            obj.detailsDTO = _emergencySetup.GetRecordOfTodayPeople(DateTime.Now).list;

            obj.buildAreaDTO = new List<BuildingAreaDTO>();
            obj.buildAreaDTO = _buildingArea.GetBuildingAreas(null).list.Where(x => x.BuildingAreaId != 1 && x.BuildingAreaId != 2).ToList();

            return View(obj);
        }

        public ActionResult EmergencyOverview()
        {
            return View();
        }

        public ActionResult EmergencyHelpline()
        {
            return View();
        }

        public ActionResult Reports(string repoDate)
        {
            if (!string.IsNullOrEmpty(repoDate))
            {
                DateTime startingDate = DateTime.Parse(repoDate);
                ViewBag.attendRepo = _emergencySetup.GetRecordOfTodayPeople(startingDate);
            }
            ViewBag.attendanceDayz = _emergencySetup.GetDays().list;
            return View();
        }

        public ActionResult AttendanceReport()
        {
            ViewBag.allUsers = _userSetup.GetUsers(null, null, null).list;

            return View();
        }

        [HttpPost]
        public ActionResult AttendanceReport(DateTime fromDate, DateTime toDate, string user)
        {

            // Validation: Check if fromDate is after toDate
            if (fromDate > toDate)
            {
                ViewBag.Error = "From Date cannot be greater than To Date.";
                return View(); // Optionally, return the same view or a different one
            }

            List<EntityAttendance> issueReport = new List<EntityAttendance>();

            for (DateTime date = fromDate; date <= toDate; date = date.AddDays(1))
            {
                List<ProtocolDetailsDTO> reportList = new List<ProtocolDetailsDTO>();

                var data = _emergencySetup.GetRecordOfTodayPeople(date).list;
                if (data!=null && data.Count()> 0)
                {

                    if (!string.IsNullOrEmpty(user))
                    {
                        if (user != "All")
                        {
                            long id = Convert.ToInt64(user);
                            data = data.Where(m => m.userID == id).ToList();
                        }
                        reportList.AddRange(data);
                    }
                    else
                    {
                        reportList.AddRange(data);
                    }

                    issueReport.Add(new EntityAttendance()
                    {
                        reportList = reportList,
                        reportDate = date
                    });
                }

            }

            ViewBag.allUsers = _userSetup.GetUsers(null, null, null).list;

            return View(issueReport); 
        }

        public ActionResult EmployeeLoggingReport()
        {
            ViewBag.allUsers = _userSetup.GetUsers(null, null, null).list;
            return View();
        }

        [HttpPost]
        public ActionResult EmployeeLoggingReport(DateTime fromDate, DateTime toDate, string user)
        {
            // Validation: Check if fromDate is after toDate
            List<ProtocolDetailsDTO> repolist = new List<ProtocolDetailsDTO>();
            if (!string.IsNullOrEmpty(user))
            {
                if (user != "0")
                {
                    long id = Convert.ToInt64(user);
                    var data = _emergencySetup.GetIndoorPersonTracking(fromDate).list;
                    string userName = "";
                    User obj = new User();
                    if (data != null && data.Count() > 0)
                    {
                        data = data.Where(m => m.userID == id).ToList();
                        repolist.AddRange(data);
                        ViewBag.user = _userSetup.GetUsers(id, null, null).list.FirstOrDefault();
                    }
                }
            }

            ViewBag.allUsers = _userSetup.GetUsers(null, null, null).list;

            return View(repolist);
        }
        
        #region Users
        public ActionResult UserList()
        {
            List<User> users = _context.tblusers.AsNoTracking().ToList();

            List<UserEntity> userEntityList = new List<UserEntity>(users.Count); // Pre-allocate capacity for better performance

            foreach (var user in users)
            {
                userEntityList.Add(new UserEntity
                {
                    E_IdCard = user.E_IdCard,
                    E_Name = user.E_Name,
                    Mode = user.Mode,
                    UserImage = user.UserImage,
                    PersonType = user.PersonType,
                    status = user.status
                });
            }
            //List<UserEntity> userEntityList = new List<UserEntity>();
            return View(userEntityList);
        }

        public ActionResult CreateUser()
        {
            UserEntity userEntity = new UserEntity();
            userEntity.E_IdCard = HelperSection.generateUniQueNumber();
            return View(userEntity);
        }

        [HttpPost]
        public async Task<ActionResult> CreateUser(UserEntity userEntity)
        {
            try
            {
                if (userEntity.postedImg is null)
                {
                    return View(userEntity);
                }

                var client = new HttpClient();
                var requestMessage = new HttpRequestMessage(HttpMethod.Post, _shemsEntity.AddUserWithAllDevices);
                userEntity.PersonType = "0";
                userEntity.UserImage = await HelperSection.ConvertIFormFileToBase64Async(userEntity.postedImg);
                userEntity.E_IdCard = HelperSection.RemoveString(userEntity.E_IdCard);
                var content = new StringContent(JsonSerializer.Serialize(new
                {
                    key = _shemsEntity.Key,
                    IdCard = userEntity.E_IdCard,
                    Name = userEntity.E_Name,
                    PersonType = userEntity.PersonType,
                    Mode = userEntity.Mode,
                    UserImage = userEntity.UserImage,
                }), System.Text.Encoding.UTF8, "application/json");
                requestMessage.Content = content;
                var response = await client.SendAsync(requestMessage);

                if (response.IsSuccessStatusCode)
                {
                    string rest = await response.Content.ReadAsStringAsync();
                    UserRegResponse userRegResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<UserRegResponse>(rest);
                    if (userRegResponse != null)
                    {
                        if (userRegResponse.statusCode == 200)
                        {

                            User userDb = new User();
                            userDb.E_IdCard = userEntity.E_IdCard;
                            userDb.UserImage = userEntity.UserImage;
                            userDb.status = true;
                            userDb.E_Name = userEntity.E_Name;
                            userDb.Mode = userEntity.Mode;
                            userDb.PersonType = userEntity.PersonType;
                            userDb.Password = "123";
                            userDb.ConnectionId = "xyz";
                            userDb.Rfid = "xyz";
                            userDb.RoleId = 1;

                            _context.tblusers.Add(userDb);

                            int x = _context.SaveChanges();

                            ViewBag.message = userRegResponse.message;
                        }
                        else
                        {
                            ViewBag.message = userRegResponse.message;
                            return View(userEntity);
                        }
                    }
                    else
                    {
                        ViewBag.message = userRegResponse.message;
                        return View(userEntity);
                    }
                }

            }
            catch (Exception ex)
            {

            }
            
            return RedirectToAction("UserList");
        }

        public async Task<ActionResult> DetailUser(string id)
        {
            UserDTO getUser = new UserDTO();
            if (!string.IsNullOrEmpty(id))
            {
                //long idCard = Convert.ToInt64(id);
                getUser = _userSetup.GetUsers(null, id, null).list.FirstOrDefault();   
            }
            return View(getUser);
        }

        public async Task<ActionResult> InActiveUser(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                var userRow = _context.tblusers.Where(m => m.E_IdCard == id).FirstOrDefault();
                if (userRow!=null)
                {
                    if (userRow.status)
                    {
                        userRow.status = false;
                    }
                    else
                    {
                        userRow.status = true;
                    }
                }

                int x = _context.SaveChanges();
                if (x > 0)
                {
                    TempData["ShowNotification"] = ActionMessage.SuccessRemarks;
                }
                else
                {
                    TempData["ShowNotification"] = ActionMessage.FailRemarks;
                }
            }
            return RedirectToAction("UserList");
        }

        #endregion


        #region Administrator
        public ActionResult ManagementList()
        {
            List<AdminDTO> users = _userSetup.GetAdmins(null).list;

            return View(users);
        }

        public ActionResult CreateAdmin()
        {
            AdminDTO userEntity = new AdminDTO();
            return View(userEntity);
        }

        [HttpPost]
        public async Task<ActionResult> CreateAdmin(AdminDTO userEntity)
        {
            ActionResponse result = new ActionResponse();
            try
            {
                if (userEntity!=null && !string.IsNullOrEmpty(userEntity.email) 
                    && !string.IsNullOrEmpty(userEntity.userName))
                {
                    userEntity.password = PasswordGenerator.GeneratePassword();

                    result =_userSetup.AddAdmin(userEntity);
                   
                    ViewBag.message = result.message;
                }
                else
                {
                    ViewBag.message = result.message;
                    return View(userEntity);
                }

            }
            catch (Exception ex)
            {}

            return RedirectToAction("ManagementList");
        }

        public async Task<ActionResult> AdminDetails(string id)
        {
            AdminDTO getUser = new AdminDTO();
            if (!string.IsNullOrEmpty(id))
            {
                long userId = Convert.ToInt64(id);
                getUser = _userSetup.GetAdmins(userId).list.FirstOrDefault();
            }
            return View(getUser);
        }

        public async Task<ActionResult> InActiveAdmin(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                int adminId = Convert.ToInt32(id);
                var userRow = _context.tbladministrator.Where(m => m.ID == adminId).FirstOrDefault();
                if (userRow != null)
                {
                    if (userRow.status)
                    {
                        userRow.status = false;
                    }
                    else
                    {
                        userRow.status = true;
                    }
                }

                int x = _context.SaveChanges();
                if (x > 0)
                {
                    TempData["ShowNotification"] = ActionMessage.SuccessRemarks;
                }
                else
                {
                    TempData["ShowNotification"] = ActionMessage.FailRemarks;
                }
            }
            return RedirectToAction("ManagementList");
        }

        #endregion

        public ActionResult EmployeeDetection()
        {
            return View();
        }


        #region IndoorPoints Setup

        public ActionResult IndoorPoints()
        {
            List<BuildingAreaDTO> list = new List<BuildingAreaDTO>();
            list = _buildingArea.GetBuildingAreas(null).list;
            return View(list);
        }

        public ActionResult CreatePoint()
        {
            var items = new List<SelectListItem>();

            var devices = _buildingArea.GetnotAssignedDevices().list;
            if (devices is not null)
            {
                foreach (var item in devices)
                {
                    items.Add(new SelectListItem()
                    {
                        Value = item.DeviceId.ToString(),
                        Text = item.DeviceName
                    });
                }

                ViewBag.Options = new SelectList(items, "Value", "Text");
            }

            return View();
        }

        [HttpPost]
        public ActionResult CreatePoint(BuildingAreaDTO area)
        {
            if (area is not null)
            {
                var data = _buildingArea.AddBuildingArea(area);
                if (data.status != ActionStatus.Success)
                {
                    return View(area);
                }
            }

            return RedirectToAction("IndoorPoints");
        }

        public ActionResult EditPoint(string id)
        {
            BuildingAreaDTO obj = new BuildingAreaDTO();

            if (int.TryParse(id, out int areaId))
            {
                var items = new List<SelectListItem>();
                var devices = _buildingArea.GetnotAssignedDevices().list;
                if (devices is not null)
                {
                    foreach (var item in devices)
                    {
                        items.Add(new SelectListItem()
                        {
                            Value = item.DeviceId.ToString(),
                            Text = item.DeviceName
                        });
                    }

                    ViewBag.Options = new SelectList(items, "Value", "Text");
                }

                var lifes = new List<SelectListItem>();
                lifes.Add(new SelectListItem()
                {
                    Value = "0",
                    Text = "Nill"
                });

                lifes.Add(new SelectListItem()
                {
                    Value = "1",
                    Text = "Fired."
                });

                ViewBag.lifes = new SelectList(lifes, "Value", "Text");

                obj = _buildingArea.GetBuildingAreas(areaId).list.FirstOrDefault();
                return View(obj);
            }
            else
            {
                // message
            }
            return RedirectToAction("IndoorPoints");
        }

        [HttpPost]
        public ActionResult EditPoint(BuildingAreaDTO area)
        {
            BuildingAreaDTO obj = new BuildingAreaDTO();

            var response = _buildingArea.EditBuildingArea(area);
            if (response.status != ActionStatus.Success)
            {
                return View(area);
            }
            return RedirectToAction("IndoorPoints");
        }

        #endregion
    }
}
