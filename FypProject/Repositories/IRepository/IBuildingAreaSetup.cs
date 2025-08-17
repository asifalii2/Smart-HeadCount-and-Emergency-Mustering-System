using FypProject.Database.Tables;
using FypProject.Models;

namespace FypProject.Repositories.IRepository
{
    public interface IBuildingAreaSetup
    {
        #region Device Setup

        #endregion
        ActionResponseList<Devices> GetRegisteredDevices(int? deviceId);
        ActionResponseList<Devices> GetnotAssignedDevices();
        ActionResponse RegisterDevice(Devices device);
        ActionResponse EditDevice(Devices devices);

        #region Building Area Setup
        ActionResponseList<BuildingAreaDTO> GetBuildingAreas(int? buildingAreaId);
        ActionResponse AddBuildingArea(BuildingAreaDTO area);
        ActionResponse EditBuildingArea(BuildingAreaDTO area);
        #endregion
    }
}
