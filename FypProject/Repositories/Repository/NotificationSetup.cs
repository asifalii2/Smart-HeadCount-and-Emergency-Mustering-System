using Dapper;
using System.Data;
using FypProject.Database;
using FypProject.Database.Tables;
using FypProject.Models;
using Microsoft.EntityFrameworkCore;
using FypProject.Repositories.IRepository;

namespace FypProject.Repositories.Repository
{
    public class NotificationSetup : INotificationSetup
    {
        private readonly ProjectContext _context;
        public NotificationSetup(ProjectContext projectContext)
        {
            _context = projectContext;
        }
        //G
        public ActionResponseList<NotificationDTO> GetNotifications()
        {
            ActionResponseList<NotificationDTO> responseList = new ActionResponseList<NotificationDTO>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<NotificationDTO>("sp_notifications", parameter, commandType: CommandType.StoredProcedure).ToList();
                string message = parameter.Get<string>("MessageOut");

                if (message.Equals("success"))
                {
                    responseList.code = ActionCode.successCode;
                    responseList.status = ActionStatus.Success;
                    responseList.message = ActionMessage.FetchData;
                }
                else
                {
                    responseList.code = ActionCode.successCode;
                    responseList.status = ActionStatus.Info;
                    responseList.message = ActionMessage.NoDataFound;
                    responseList.list = new List<NotificationDTO>();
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

        //U
        public ActionResponse UpdateNotification(long notifyID,bool isRead)
        {
            ActionResponse responseList = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "U", dbType: DbType.String);
                parameter.Add("@Session",1 , dbType: DbType.Int32);
                parameter.Add("@NotifyID", notifyID, dbType: DbType.Int64);
                parameter.Add("@isRead", isRead, dbType: DbType.Boolean);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_notifications", parameter, commandType: CommandType.StoredProcedure);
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
                    responseList.status = ActionStatus.Fail;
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

        //I
        public ActionResponse AddNotification(Notifications notify)
        {
            ActionResponse responseList = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "I", dbType: DbType.String);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@Title", notify.Title, dbType: DbType.String);
                parameter.Add("@Body", notify.Body, dbType: DbType.String);
                parameter.Add("@from_userID", notify.from_userID, dbType: DbType.Int64);
                if (notify.to_userID != 0)
                {
                    parameter.Add("@to_userID", notify.to_userID, dbType: DbType.Int64);
                }
                
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_notifications", parameter, commandType: CommandType.StoredProcedure);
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
                    responseList.status = ActionStatus.Fail;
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
    }
}
