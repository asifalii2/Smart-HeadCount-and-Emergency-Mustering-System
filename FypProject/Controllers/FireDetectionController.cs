using System.Net;
using System.Net.Mail;
using FypProject.Database;
using FypProject.Database.Tables;
using FypProject.Hubs;
using FypProject.Models;
using FypProject.Repositories.IRepository;
using FypProject.Repositories.Repository;
using FypProject.Utility.ApplicationProgrammingInterface;
using FypProject.Utility.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace FypProject.Controllers
{
    public class FireDetectionController: Controller
    {
        private readonly IHubContext<FaceTerminalHub> _hubContext;
        private readonly IEmergencySystemSetup _emergencySystem;
        private readonly IBuildingAreaSetup _buildingArea;
        private readonly IUserSetup _userSetup;

        public FireDetectionController(IHubContext<FaceTerminalHub> hubContext,ProjectContext projectContext)
        {
            _hubContext = hubContext;
            _emergencySystem = new EmergencySystemSetup(projectContext);
            _buildingArea = new BuildingAreaSetup(projectContext);
            _userSetup = new UserSetup(projectContext);
        }

        [HttpPost]
        
        public async Task<ActionResult> fireBreakoutAlert([FromBody] FireBreakOut breakOut)
        {
            Protocol obj = new Protocol();
            obj.startingTime = DateTime.UtcNow;
            //obj.location = breakOut.breakoutPlace;
            obj.ProtocolName = breakOut.breakoutPlace + "- Protocol";
            obj.BuildingAreaId = breakOut.breakoutID;

            _emergencySystem.StartProtocol(obj);

            BuildingAreaDTO areaDTO = new BuildingAreaDTO();
            areaDTO.life = false;
            areaDTO.BuildingAreaId = breakOut.breakoutID;
            _buildingArea.EditBuildingArea(areaDTO);


            breakOut.flameIntensity = HelperSection.GetRandomNumberBetween50And100();
            breakOut.smokeLevel = HelperSection.GetRandomNumberBetween50And100();


            await _hubContext.Clients.All.SendAsync("FireBreakOutTest", breakOut);

            await _hubContext.Clients.All.SendAsync("FireLevel", breakOut);
            await _hubContext.Clients.All.SendAsync("SmokeLevel", breakOut);


            EmailToFaculty(breakOut.breakoutPlace);

            return Ok(breakOut);
        }

        [HttpGet]
        public async Task<ActionResult> testNotification(string empCode)
        {
            var user = _userSetup.GetUsers(null, empCode, null).list.FirstOrDefault();

            var data = new
            {
                e_Name = user.E_Name,
                buildingAreaPoint = "Entrance",
                timestamp = DateTime.UtcNow,
                avatarUrl = user.UserImage
            };

            await _hubContext.Clients.All.SendAsync("NotifyMe", data);
            return Ok();
        }



        [HttpPost]
        public async Task<ActionResult> emergencyLevel([FromBody] FireBreakOut entityLevel)
        {
            entityLevel.flameIntensity = 0;
            if (entityLevel!=null)
            {
                if (entityLevel.fireLevel != 0)
                {
                    if (entityLevel.fireLevel == 1)
                    {
                        entityLevel.flameIntensity += 33;
                    }
                    else if (entityLevel.fireLevel == 2)
                    {
                        entityLevel.flameIntensity += 66;
                    }
                    else
                    {
                        entityLevel.flameIntensity += 99;
                    }
                }
                else
                {
                    entityLevel.smokeLevel = 0;
                }
            }

            await _hubContext.Clients.All.SendAsync("FireLevel", entityLevel);
            await _hubContext.Clients.All.SendAsync("SmokeLevel", entityLevel);

            return Ok(entityLevel);
        }

        [HttpPost]
        public async Task<ActionResult> TurnOffAlert()
        {
            
            _emergencySystem.StopProtocol();

            //await _hubContext.Clients.All.SendAsync("FireBreakOutTest", breakOut);

            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult> GetAreasStatus()
        {
            int CODE = 200;
            string MESSAGE = "";
            List<BuildingAreaDTO> list = new List<BuildingAreaDTO>();

            var excludedIds = new List<int> { 1, 2, 4 };
            list = _buildingArea.GetBuildingAreas(null).list
                                .Where(x => !excludedIds.Contains(x.BuildingAreaId))
                                .ToList();


            //list = _buildingArea.GetBuildingAreas(null).list.Where(x => x.BuildingAreaId != 1 || x.BuildingAreaId != 2 || x.BuildingAreaId != 4).ToList();
            if (list.Any())
            {
                MESSAGE = ActionMessage.FetchData;
            }
            else
            {
                CODE = 400;
                MESSAGE = ActionMessage.NoDataFound;
            }

            return Json(new
            {
                code = CODE,
                message = MESSAGE,
                details = list
            });
        }

        public void EmailToFaculty(string area)
        {
            string username = "smartheadcountemergencysystem@gmail.com";
            string password = "wwxl mkki gmkj mzso";
            string body = "";

            try
            {

                SmtpClient smtp = new SmtpClient();
                smtp.Port = 587;
                smtp.Host = "smtp.gmail.com";

                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(username, password);


                string room = area;
                MailMessage mail = new MailMessage();
                mail.Subject = $"Fire Alert near {room}";
                mail.From = new MailAddress(username);
                
                mail.IsBodyHtml = true;
                mail.Body = $@"
                <html>
                <head>
                    <style>
                        body {{
                            font-family: Arial, sans-serif;
                            color: #333333;
                            line-height: 1.6;
                        }}
                        .container {{
                            padding: 20px;
                            border: 1px solid #dddddd;
                            border-radius: 5px;
                            background-color: #f9f9f9;
                            max-width: 600px;
                            margin: auto;
                        }}
                        .header {{
                            font-size: 20px;
                            font-weight: bold;
                            color: #d9534f;
                        }}
                        .message {{
                            margin-top: 10px;
                            font-size: 16px;
                        }}
                        .footer {{
                            margin-top: 20px;
                            font-size: 14px;
                            color: #777777;
                        }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>Emergency Alert: Fire Detected</div>
                        <div class='message'>
                            An active fire has been detected near <strong>{room}</strong>.<br/>
                            All personnel in the area must <strong>evacuate immediately</strong> to their nearest assembly point.<br/>
                            Please remain calm and follow the emergency protocols.
                        </div>
                        <div class='footer'>
                            This is an automated message from the Safety Management System.<br/>
                            Please do not reply to this email.
                        </div>
                    </div>
                </body>
                </html>";

                var adminList = _userSetup.GetAdmins(null).list;
                if (adminList.Any())
                {
                    var admins = adminList.Where(m => m.status == true).ToList();
                    foreach (var item in adminList)
                    {
                        mail.To.Add(item.email);
                    }
                    smtp.Send(mail);
                }

            }
            catch (Exception ex)
            { }

        }
    }
}
