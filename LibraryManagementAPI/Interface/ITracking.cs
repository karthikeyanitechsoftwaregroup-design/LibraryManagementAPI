using LibraryManagementAPI.Model;

namespace LibraryManagementAPI.Interface
{
    public interface ITracking
    {
        IEnumerable<TrackingModelById> GetAllTracking();
        TrackingModelById GetTrackingById(int id);
        string CreateTracking(TrackingModel model);
        string UpdateTracking(TrackingModel model);
        string DeleteTracking(int id);
    }
}
