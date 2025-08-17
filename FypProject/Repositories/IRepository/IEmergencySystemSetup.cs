using FypProject.Database.Tables;
using FypProject.Models;

namespace FypProject.Repositories.IRepository
{
    public interface IEmergencySystemSetup
    {
        ActionResponseList<ProtocolDetailsDTO> GetIndoorPersonTracking(DateTime? startingTime);
        ActionResponseList<ProtocolDetailsDTO> ProtocolDetails(DateTime? startingTime, DateTime? endingTime);
        ActionResponse RecordPersonEntrance(EmployeeTracking employeeTracking);
        ActionResponse IndoorPersonTracking(EmployeePositioningDTO employeePositioning);
        ActionResponse StartProtocol(Protocol protocol);
        ActionResponse StopProtocol();
        ActionResponseList<ProtocolDetailsDTO> GetRecordOfTodayPeople(DateTime? startingTime);
        ActionResponseList<ProtocolDetailsDTO> RatioOfExitTodayPeople(int roleId);
        ActionResponseList<ProtocolDetailsDTO> RatioOfEntranceTodayPeople(int roleId);
        ActionResponseList<ProtocolDetailsDTO> GetDays();
    }
}
