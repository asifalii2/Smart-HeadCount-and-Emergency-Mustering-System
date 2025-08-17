using Dapper;
using System.Data;
using FypProject.Database;
using FypProject.Database.Tables;
using FypProject.Models;
using Microsoft.EntityFrameworkCore;
using FypProject.Repositories.IRepository;
using System.Net.Mail;
using System.Net;

namespace FypProject.Repositories.Repository
{
    public class UserSetup : IUserSetup
    {
        private readonly ProjectContext _context;
        public UserSetup(ProjectContext projectContext)
        {
            _context = projectContext;
        }

        #region Roles
        public ActionResponseList<Role> GetRoles()
        {
            ActionResponseList<Role> responseList = new ActionResponseList<Role>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<Role>("sp_userDetails", parameter, commandType: CommandType.StoredProcedure).ToList();
                string message = parameter.Get<string>("MessageOut");

                if (message.Equals("success"))
                {
                    responseList.code = ActionCode.successCode;
                    responseList.status = ActionStatus.Success;
                    responseList.message = ActionMessage.FetchData;
                }
                else
                {
                    responseList.code = ActionCode.failureCode;
                    responseList.status = ActionStatus.Info;
                    responseList.message = ActionMessage.NoDataFound;
                }
            }
            catch (Exception ex)
            {
                responseList.code = ActionCode.Exception;
                responseList.message = ActionMessage.ApplicationException;
                responseList.status = ActionStatus.Fail;
            }
            finally
            {
                connection.Close();
            }

            return responseList;

        }
        #endregion

        #region Users
        public ActionResponseList<UserDTO> GetUsers(long? userId,string? E_IdCard,string? pass)
        {
            ActionResponseList<UserDTO> responseList = new ActionResponseList<UserDTO>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@Session", 2, dbType: DbType.Int32);
                parameter.Add("@userID", userId, dbType: DbType.Int64);
                parameter.Add("@E_IdCard", E_IdCard, dbType: DbType.String);
                parameter.Add("@Password", pass, dbType: DbType.String);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<UserDTO>("sp_userDetails", parameter, commandType: CommandType.StoredProcedure).ToList();
                string message = parameter.Get<string>("MessageOut");

                if (message.Equals("success"))
                {
                    responseList.code = ActionCode.successCode;
                    responseList.status = ActionStatus.Success;
                    responseList.message = ActionMessage.FetchData;
                }
                else
                {
                    responseList.code = ActionCode.failureCode;
                    responseList.status = ActionStatus.Info;
                    responseList.message = ActionMessage.NoDataFound;
                }
            }
            catch (Exception ex)
            {
                responseList.code = ActionCode.Exception;
                responseList.message = ActionMessage.ApplicationException;
                responseList.status = ActionStatus.Fail;
            }
            finally
            {
                connection.Close();
            }

            return responseList;

        }
        public ActionResponse AddUser(UserDTO user)
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "I", dbType: DbType.String);
                parameter.Add("@E_IdCard", user.E_IdCard, dbType: DbType.String);
                parameter.Add("@E_Name", user.E_Name, dbType: DbType.String);
                parameter.Add("@PersonType", user.PersonType, dbType: DbType.String);
                parameter.Add("@Mode", user.Mode, dbType: DbType.String);
                parameter.Add("@UserImage", user.UserImage, dbType: DbType.String);
                parameter.Add("@Password", user.Password, dbType: DbType.String);
                parameter.Add("@status", user.status, dbType: DbType.Boolean);
                parameter.Add("@RoleId", user.RoleId, dbType: DbType.Int32);
                parameter.Add("@Rfid", user.Rfid, dbType: DbType.String);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_verification", parameter, commandType: CommandType.StoredProcedure);
                string message = parameter.Get<string>("MessageOut");

                if (message.Equals("success"))
                {
                    response.code = ActionCode.successCode;
                    response.status = ActionStatus.Success;
                    response.message = ActionMessage.SuccessRemarks;
                }
                else
                {
                    response.code = ActionCode.failureCode;
                    response.status = ActionStatus.Fail;
                    response.message = ActionMessage.FailRemarks;
                }
            }
            catch (Exception ex)
            {
                response.code = ActionCode.Exception;
                response.message = ActionMessage.ApplicationException;
                response.status = ActionStatus.Fail;
            }
            finally
            {
                connection.Close();
            }

            return response;
        }
        public ActionResponse EditUser(UserDTO user)
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "U", dbType: DbType.String);
                parameter.Add("@E_IdCard", user.E_IdCard, dbType: DbType.String);
                parameter.Add("@E_Name", user.E_Name, dbType: DbType.String);
                parameter.Add("@PersonType", user.PersonType, dbType: DbType.String);
                parameter.Add("@Mode", user.Mode, dbType: DbType.String);
                parameter.Add("@UserImage", user.UserImage, dbType: DbType.String);
                parameter.Add("@Password", user.Password, dbType: DbType.String);
                parameter.Add("@status", user.status, dbType: DbType.Boolean);
                parameter.Add("@RoleId", user.RoleId, dbType: DbType.Int32);
                parameter.Add("@Rfid", user.Rfid, dbType: DbType.String);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_verification", parameter, commandType: CommandType.StoredProcedure);
                string message = parameter.Get<string>("MessageOut");

                if (message.Equals("success"))
                {
                    response.code = ActionCode.successCode;
                    response.status = ActionStatus.Success;
                    response.message = ActionMessage.SuccessRemarks;
                }
                else
                {
                    response.code = ActionCode.failureCode;
                    response.status = ActionStatus.Fail;
                    response.message = ActionMessage.FailRemarks;
                }
            }
            catch (Exception ex)
            {
                response.code = ActionCode.Exception;
                response.message = ActionMessage.ApplicationException;
                response.status = ActionStatus.Fail;
            }
            finally
            {
                connection.Close();
            }

            return response;
        }
        #endregion

        #region Administrator
        public ActionResponseList<AdminDTO> GetAdmins(long? Id)
        {
            ActionResponseList<AdminDTO> responseList = new ActionResponseList<AdminDTO>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@Session", 3, dbType: DbType.Int32);
                parameter.Add("@userID", Id, dbType: DbType.Int64);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<AdminDTO>("sp_userDetails", parameter, commandType: CommandType.StoredProcedure).ToList();
                string message = parameter.Get<string>("MessageOut");

                if (message.Equals("success"))
                {
                    responseList.code = ActionCode.successCode;
                    responseList.status = ActionStatus.Success;
                    responseList.message = ActionMessage.FetchData;
                }
                else
                {
                    responseList.code = ActionCode.failureCode;
                    responseList.status = ActionStatus.Info;
                    responseList.message = ActionMessage.NoDataFound;
                }
            }
            catch (Exception ex)
            {
                responseList.code = ActionCode.Exception;
                responseList.message = ActionMessage.ApplicationException;
                responseList.status = ActionStatus.Fail;
            }
            finally
            {
                connection.Close();
            }

            return responseList;

        }

        public ActionResponse AddAdmin(AdminDTO userEntity)
        {
            ActionResponse responseList = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                SendUserPassword(userEntity.email,userEntity.userName,userEntity.password);

                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "I", dbType: DbType.String);
                parameter.Add("@Session", 2, dbType: DbType.Int32);
                parameter.Add("@userName", userEntity.userName, dbType: DbType.String);
                parameter.Add("@email", userEntity.email, dbType: DbType.String);
                parameter.Add("@Password", userEntity.password, dbType: DbType.String);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_userDetails", parameter, commandType: CommandType.StoredProcedure);
                string message = parameter.Get<string>("MessageOut");

                if (message.Equals("success"))
                {
                    responseList.code = ActionCode.successCode;
                    responseList.status = ActionStatus.Success;
                    responseList.message = ActionMessage.SuccessRemarks;
                }
                else
                {
                    responseList.code = ActionCode.failureCode;
                    responseList.status = ActionStatus.Info;
                    responseList.message = ActionMessage.FailRemarks;
                }
            }
            catch (Exception ex)
            {
                responseList.code = ActionCode.Exception;
                responseList.message = ActionMessage.ApplicationException;
                responseList.status = ActionStatus.Fail;
            }
            finally
            {
                connection.Close();
            }

            return responseList;

        }

        public ActionResponse SendUserPassword(string recipientEmail, string userName, string userPassword)
        {
            ActionResponse result = new ActionResponse();
            string senderEmail = "smartheadcountemergencysystem@gmail.com";
            string senderPassword = "wwxl mkki gmkj mzso";

            try
            {
                SmtpClient smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(senderEmail, senderPassword)
                };

                MailMessage mail = new MailMessage
                {
                    From = new MailAddress(senderEmail),
                    Subject = "Your Account Password",
                    IsBodyHtml = true,
                    Body = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <h2>Hi {userName},</h2>
                        <p>Your account password is: <strong>{userPassword}</strong></p>
                        <p>Don't share your credentials. Keep it sceret!</p>
                        <br/>
                        <p>Regards,<br/>Support Team</p>
                    </body>
                    </html>"
                };

                mail.To.Add(recipientEmail);

                smtp.Send(mail);

                result.code = "00";
                result.message = ActionMessage.SuccessRemarks;
                result.status = ActionStatus.Success;
            }
            catch (Exception ex)
            {
                result.code = "00";
                result.message = ex.Message;
                result.status = ActionStatus.Success;
            }

            return result;
        }

        #endregion
    }
}
