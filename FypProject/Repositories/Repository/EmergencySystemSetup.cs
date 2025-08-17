using Dapper;
using System.Data;
using FypProject.Database;
using FypProject.Models;
using Microsoft.EntityFrameworkCore;
using FypProject.Database.Tables;
using FypProject.Repositories.IRepository;

namespace FypProject.Repositories.Repository
{
    public class EmergencySystemSetup : IEmergencySystemSetup
    {
        private readonly ProjectContext _context;
        public EmergencySystemSetup(ProjectContext projectContext)
        {
            _context = projectContext;
        }

        //G

        public ActionResponseList<ProtocolDetailsDTO> GetIndoorPersonTracking(DateTime? startingTime)
        {
            ActionResponseList<ProtocolDetailsDTO> responseList = new ActionResponseList<ProtocolDetailsDTO>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@startingTime", startingTime, dbType: DbType.DateTime);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<ProtocolDetailsDTO>("sp_emergencySystem", parameter, commandType: CommandType.StoredProcedure).ToList();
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
                    responseList.status = ActionStatus.Success;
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

        public ActionResponseList<ProtocolDetailsDTO> ProtocolDetails(DateTime? startingTime,DateTime? endingTime)
        {
            ActionResponseList<ProtocolDetailsDTO> responseList = new ActionResponseList<ProtocolDetailsDTO>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@startingTime", startingTime, dbType: DbType.DateTime);
                parameter.Add("@endingTime", endingTime, dbType: DbType.DateTime);
                parameter.Add("@Session", 2, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<ProtocolDetailsDTO>("sp_emergencySystem", parameter, commandType: CommandType.StoredProcedure).ToList();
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
                    responseList.status = ActionStatus.Success;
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

        public ActionResponseList<ProtocolDetailsDTO> GetRecordOfTodayPeople(DateTime? startingTime)
        {
            ActionResponseList<ProtocolDetailsDTO> responseList = new ActionResponseList<ProtocolDetailsDTO>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@startingTime", startingTime, dbType: DbType.DateTime);                
                parameter.Add("@Session", 3, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<ProtocolDetailsDTO>("sp_emergencySystem", parameter, commandType: CommandType.StoredProcedure).ToList();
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
                    responseList.status = ActionStatus.Success;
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

        public ActionResponseList<ProtocolDetailsDTO> RatioOfEntranceTodayPeople(int roleId)
        {
            ActionResponseList<ProtocolDetailsDTO> responseList = new ActionResponseList<ProtocolDetailsDTO>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@Session", 4, dbType: DbType.Int32);
                parameter.Add("@RoleId", roleId, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<ProtocolDetailsDTO>("sp_emergencySystem", parameter, commandType: CommandType.StoredProcedure).ToList();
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
                    responseList.status = ActionStatus.Success;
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

        public ActionResponseList<ProtocolDetailsDTO> RatioOfExitTodayPeople(int roleId)
        {
            ActionResponseList<ProtocolDetailsDTO> responseList = new ActionResponseList<ProtocolDetailsDTO>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@Session", 5, dbType: DbType.Int32);
                parameter.Add("@RoleId", roleId, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<ProtocolDetailsDTO>("sp_emergencySystem", parameter, commandType: CommandType.StoredProcedure).ToList();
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
                    responseList.status = ActionStatus.Success;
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
        
        public ActionResponseList<ProtocolDetailsDTO> GetDays()
        {
            ActionResponseList<ProtocolDetailsDTO> responseList = new ActionResponseList<ProtocolDetailsDTO>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@Session", 6, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<ProtocolDetailsDTO>("sp_emergencySystem", parameter, commandType: CommandType.StoredProcedure).ToList();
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
                    responseList.status = ActionStatus.Success;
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
        // IU

        public ActionResponse RecordPersonEntrance(EmployeeTracking employeeTracking)
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "IU", dbType: DbType.String);
                parameter.Add("@Entry_VerificationID", employeeTracking.Entry_VerficationID, dbType: DbType.Int32);
                parameter.Add("@userID", employeeTracking.userID, dbType: DbType.Int64);
                parameter.Add("@DeviceName", employeeTracking.DeviceName, dbType: DbType.Int32);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_emergencySystem", parameter, commandType: CommandType.StoredProcedure);
                string message = parameter.Get<string>("MessageOut");

                if (message.Equals("success"))
                {
                    response.code = ActionCode.successCode;
                    response.status = ActionStatus.Success;
                    response.message = ActionMessage.SuccessRemarks;
                }
                else if (message.Equals("Duplicate Data Found"))
                {
                    response.code = ActionCode.successCode;
                    response.status = ActionStatus.Success;
                    response.message = message;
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

        public ActionResponse IndoorPersonTracking(EmployeePositioningDTO employeePositioning)
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "IU", dbType: DbType.String);
                parameter.Add("@DeviceName", employeePositioning.DeviceName, dbType: DbType.String);
                parameter.Add("@userID", employeePositioning.userID, dbType: DbType.Int64);
                parameter.Add("@Exit_VerificationID", employeePositioning.Exit_VerficationID, dbType: DbType.Int32);
                parameter.Add("@Session", 2, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_emergencySystem", parameter, commandType: CommandType.StoredProcedure);
                string message = parameter.Get<string>("MessageOut");

                if (message.Equals("success"))
                {
                    response.code = ActionCode.successCode;
                    response.status = ActionStatus.Success;
                    response.message = ActionMessage.SuccessRemarks;
                }
                else if (message.Equals("Duplicate Data Found"))
                {
                    response.code = ActionCode.successCode;
                    response.status = ActionStatus.Success;
                    response.message = message;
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

        public ActionResponse StartProtocol(Protocol protocol)
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "IU", dbType: DbType.String);
                parameter.Add("@ProtocolName", protocol.ProtocolName, dbType: DbType.String);
                //parameter.Add("@location", protocol.location, dbType: DbType.String);
                parameter.Add("@Session", 3, dbType: DbType.Int32);
                parameter.Add("@BuildingAreaId", protocol.BuildingAreaId, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_emergencySystem", parameter, commandType: CommandType.StoredProcedure);
                string message = parameter.Get<string>("MessageOut");

                if (message.Equals("success"))
                {
                    response.code = ActionCode.successCode;
                    response.status = ActionStatus.Success;
                    response.message = ActionMessage.SuccessRemarks;
                }
                else if (message.Equals("Already protocol has recorded."))
                {
                    response.code = ActionCode.successCode;
                    response.status = ActionStatus.Success;
                    response.message = message;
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

        public ActionResponse StopProtocol()
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "IU", dbType: DbType.String);
                parameter.Add("@Session", 4, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_emergencySystem", parameter, commandType: CommandType.StoredProcedure);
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
