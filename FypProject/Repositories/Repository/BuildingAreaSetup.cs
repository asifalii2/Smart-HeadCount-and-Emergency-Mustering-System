using Dapper;
using System.Data;
using FypProject.Database;
using FypProject.Database.Tables;
using FypProject.Models;
using Microsoft.EntityFrameworkCore;
using FypProject.Repositories.IRepository;

namespace FypProject.Repositories.Repository
{
    public class BuildingAreaSetup : IBuildingAreaSetup
    {
        private readonly ProjectContext _context;
        public BuildingAreaSetup(ProjectContext projectContext)
        {
            _context = projectContext;
        }


        #region Device Region
        public ActionResponseList<Devices> GetRegisteredDevices(int? deviceId)
        {
            ActionResponseList<Devices> responseList = new ActionResponseList<Devices>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@DeviceId", deviceId, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<Devices>("sp_buildingAreas", parameter, commandType: CommandType.StoredProcedure).ToList();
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
        public ActionResponseList<Devices> GetnotAssignedDevices()
        {
            ActionResponseList<Devices> responseList = new ActionResponseList<Devices>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@Session", 3, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<Devices>("sp_buildingAreas", parameter, commandType: CommandType.StoredProcedure).ToList();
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
        public ActionResponse RegisterDevice(Devices device)
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "I", dbType: DbType.String);
                parameter.Add("@DeviceName", device.DeviceName, dbType: DbType.String);
                parameter.Add("@IpAddress", device.IpAddress, dbType: DbType.String);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_buildingAreas", parameter, commandType: CommandType.StoredProcedure);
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
        public ActionResponse EditDevice(Devices devices)
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "U", dbType: DbType.String);
                parameter.Add("@Session", 1, dbType: DbType.Int32);
                parameter.Add("@DeviceId", devices.DeviceId, dbType: DbType.Int32);
                parameter.Add("@DeviceName", devices.DeviceName, dbType: DbType.String);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_buildingAreas", parameter, commandType: CommandType.StoredProcedure);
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

        #region Building Area
        public ActionResponseList<BuildingAreaDTO> GetBuildingAreas(int? buildingAreaId)
        {
            ActionResponseList<BuildingAreaDTO> responseList = new ActionResponseList<BuildingAreaDTO>();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "G", dbType: DbType.String);
                parameter.Add("@Session", 2, dbType: DbType.Int32);
                parameter.Add("@BuildingAreaId", buildingAreaId, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                responseList.list = connection.Query<BuildingAreaDTO>("sp_buildingAreas", parameter, commandType: CommandType.StoredProcedure).ToList();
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
        public ActionResponse AddBuildingArea(BuildingAreaDTO area)
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "I", dbType: DbType.String);
                parameter.Add("@BuildingAreaPoint", area.BuildingAreaPoint, dbType: DbType.String);
                parameter.Add("@DeviceId", area.DeviceId, dbType: DbType.Int32);
                parameter.Add("@Session", 2, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_buildingAreas", parameter, commandType: CommandType.StoredProcedure);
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
        public ActionResponse EditBuildingArea(BuildingAreaDTO area)
        {
            ActionResponse response = new ActionResponse();
            var connection = _context.Database.GetDbConnection();
            try
            {
                connection.Open();
                var parameter = new DynamicParameters();

                parameter.Add("@ProcType", "U", dbType: DbType.String);
                parameter.Add("@Session", 2, dbType: DbType.Int32);
                parameter.Add("@BuildingAreaPoint", area.BuildingAreaPoint, dbType: DbType.String);
                parameter.Add("@DeviceId", area.DeviceId, dbType: DbType.Int32);
                parameter.Add("@life", area.life, dbType: DbType.Boolean);
                parameter.Add("@BuildingAreaId", area.BuildingAreaId, dbType: DbType.Int32);
                parameter.Add("@MessageOut", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                connection.Execute("sp_buildingAreas", parameter, commandType: CommandType.StoredProcedure);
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



    }
}
