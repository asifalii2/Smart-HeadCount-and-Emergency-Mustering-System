using FypProject.Database;
using FypProject.Hubs;
using FypProject.Models;
using FypProject.Repositories.IRepository;
using FypProject.Repositories.Repository;
using FypProject.Utility.ApplicationProgrammingInterface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;

namespace FypProject.Controllers
{
    public class ReportingController : Controller
    {
        private readonly ProjectContext _context;
        private readonly IUserSetup _userSetup;
        private readonly IEmergencySystemSetup _emergencySetup;
        private readonly IHubContext<FaceTerminalHub> _hubContext;

        public ReportingController(
            IOptions<ShemsEntity> shemsEntity,
            ProjectContext context,
            IHubContext<FaceTerminalHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
            _userSetup = new UserSetup(context);
            _emergencySetup = new EmergencySystemSetup(context);
        }

        public IActionResult EmployeeLoggingReport(DateTime fromDate, DateTime toDate, string user)
        {
            if (fromDate > toDate)
            {
                return BadRequest("The 'fromDate' must be earlier than 'toDate'.");
            }

            var repolist = new List<ProtocolDetailsDTO>();

            if (!string.IsNullOrEmpty(user) && user != "0")
            {
                if (!long.TryParse(user, out long id))
                {
                    return BadRequest("Invalid user ID format.");
                }

                var dataResponse = _emergencySetup.GetIndoorPersonTracking(fromDate);
                if (dataResponse?.list != null)
                {
                    var filteredData = dataResponse.list.Where(m => m.userID == id).ToList();
                    repolist.AddRange(filteredData);
                }

                var userInfo = _userSetup.GetUsers(id, null, null);
                var allUsers = _userSetup.GetUsers(null, null, null).list;

                return Ok(new
                {
                    User = userInfo,
                    AllUsers = allUsers,
                    ReportData = repolist
                });
            }

            return Ok(new
            {
                User = (object)null,
                AllUsers = _userSetup.GetUsers(null, null, null).list,
                ReportData = repolist
            });
        }


        public IActionResult AttendanceReport(DateTime fromDate, DateTime toDate, string user)
        {
            // Validate date range
            if (fromDate > toDate)
            {
                return BadRequest("From date cannot be greater than To date.");
            }

            var issueReport = new List<EntityAttendance>();

            for (DateTime date = fromDate; date <= toDate; date = date.AddDays(1))
            {
                var dailyData = _emergencySetup.GetRecordOfTodayPeople(date)?.list;

                if (dailyData != null && dailyData.Count > 0)
                {
                    var reportList = new List<ProtocolDetailsDTO>();

                    if (!string.IsNullOrEmpty(user) && user != "All")
                    {
                        if (!long.TryParse(user, out long id))
                        {
                            return BadRequest("Invalid user ID format.");
                        }
                        dailyData = dailyData.Where(m => m.userID == id).ToList();
                    }

                    reportList.AddRange(dailyData);

                    issueReport.Add(new EntityAttendance
                    {
                        reportDate = date,
                        reportList = reportList
                    });
                }
            }

            var allUsers = _userSetup.GetUsers(null, null, null)?.list;

            return Ok(new
            {
                FromDate = fromDate,
                ToDate = toDate,
                UserFilter = user,
                AllUsers = allUsers,
                AttendanceData = issueReport
            });
        }

    }
}
