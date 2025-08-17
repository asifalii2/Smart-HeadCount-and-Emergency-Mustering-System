using Dapper;
using System.Data;
using FypProject.Database;
using FypProject.Database.Tables;
using FypProject.Models;
using Microsoft.EntityFrameworkCore;
using FypProject.Repositories.IRepository;

namespace FypProject.Repositories.Repository
{
    public class VerificationSetup : IVerificationSetup
    {
        private readonly ProjectContext _context;
        public VerificationSetup(ProjectContext projectContext)
        {
           _context = projectContext;
        }

        public ActionResponseList<Verification> GetVerifications(int? verificationId)
        {
            ActionResponseList<Verification> responseList = new ActionResponseList<Verification>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@VerificationID", verificationId, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<Verification>("sp_verification", parameter, commandType: CommandType.StoredProcedure).ToList();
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
        public ActionResponse AddVerification(string verificationType)
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "I", dbType: DbType.String);
                parameter.Add("@VerficationType", verificationType, dbType: DbType.String);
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
        public ActionResponse EditVerification(Verification verf)
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "U", dbType: DbType.String);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@VerificationID", verf.VerficationID, dbType: DbType.Int32);
                parameter.Add("@VerficationType", verf.VerficationType, dbType: DbType.String);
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
    }
}
