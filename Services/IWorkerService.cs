
using TailorShopManage.Models;

namespace TailorShopManage.Services
{
    public interface IWorkerService
    {
        Task<List<Worker>> GetAllWorkersAsync();
        Task<Worker?> GetWorkerByIdAsync(int id);
        Task<Worker?> GetWorkerByCodeAsync(string code);
        Task<List<Worker>> SearchWorkersAsync(string searchTerm);
        Task<int> AddWorkerAsync(Worker worker);
        Task UpdateWorkerAsync(Worker worker);
        Task DeleteWorkerAsync(int id);
    }
    public interface IWorkStageService
    {
        Task<List<WorkStage>> GetAllWorkStagesAsync();
        Task<WorkStage?> GetWorkStageByIdAsync(int id);
        Task<List<WorkStage>> SearchWorkStagesAsync(string searchTerm);
        Task<int> AddWorkStageAsync(WorkStage workStage);
        Task UpdateWorkStageAsync(WorkStage workStage);
        Task DeleteWorkStageAsync(int id);
    }

    public interface IWorkerTaskService
    {
        Task<List<WorkerTask>> GetAllWorkerTasksAsync();
        Task<WorkerTask?> GetWorkerTaskByIdAsync(int id);
        Task<List<WorkerTask>> GetWorkerTasksByWorkerIdAsync(int workerId);
        Task<List<WorkerTask>> GetWorkerTasksByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<WorkerTask>> GetWorkerTasksAsync(int? workerId, int? workStageId, DateTime? startDate, DateTime? endDate);
        Task<int> AddWorkerTaskAsync(WorkerTask workerTask);
        Task UpdateWorkerTaskAsync(WorkerTask workerTask);
        Task DeleteWorkerTaskAsync(int id);
    }

    public interface IReportService
    {
        Task<byte[]> ExportToExcelAsync(List<WorkerTask> tasks, string fileName);
        Task<byte[]> ExportWorkerPaymentReportAsync(int workerId, DateTime startDate, DateTime endDate);
        Task<byte[]> CompressFilesAsync(List<byte[]> files, List<string> fileNames);
    }

    public interface IDashboardService
    {
        Task<DashboardStatistic> GetDashboardStatisticsAsync();
        Task<List<WorkerPaymentStatistic>> GetTopWorkersAsync(int topCount = 10);
        Task<List<WorkerMonthlyPayment>> GetMonthlyPaymentsAsync(int months = 6);
    }


}
