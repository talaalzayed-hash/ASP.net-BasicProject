using TaskManager.Models;

namespace TaskManager.Data
{
    public interface IActivityLogRepository
    {
        IEnumerable<ActivityLog> GetLogsByTask(int taskId);
    }
    public class ActivityLogRepository : IActivityLogRepository
    {
        private readonly DataContextEF _context;

        public ActivityLogRepository(DataContextEF context)
        {
            _context = context;
        }
        public IEnumerable<ActivityLog> GetLogsByTask(int taskId)
        {
            return _context.ActivityLogs
                .Where(a => a.TaskId == taskId)
                .ToList();
        }
    }
}