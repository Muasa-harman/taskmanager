using TaskApi.Models;

namespace TaskApi.Services
{
    public interface ITaskService
    {
        IEnumerable<TaskJob> GetTasks(string? status, int? assigneeId);
        TaskJob? GetTask(int id);
        TaskJob Create(TaskJob task);
        TaskJob Update(int id, TaskJob task);
        bool Delete(int id);
    }
}
