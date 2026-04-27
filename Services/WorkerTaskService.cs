using Microsoft.EntityFrameworkCore;
using TailorShopManage.Data;
using TailorShopManage.Models;

namespace TailorShopManage.Services
{
    public class WorkerTaskService : IWorkerTaskService
    {
        private readonly AppDbContext _context;

        public WorkerTaskService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<WorkerTask>> GetAllWorkerTasksAsync()
        {
            return await _context.WorkerTasks
                .Include(wt => wt.Worker)
                .Include(wt => wt.WorkStage)
                .OrderByDescending(wt => wt.WorkDate)
                .ToListAsync();
        }

        public async Task<WorkerTask?> GetWorkerTaskByIdAsync(int id)
        {
            return await _context.WorkerTasks
                .Include(wt => wt.Worker)
                .Include(wt => wt.WorkStage)
                .FirstOrDefaultAsync(wt => wt.Id == id);
        }

        public async Task<List<WorkerTask>> GetWorkerTasksByWorkerIdAsync(int workerId)
        {
            return await _context.WorkerTasks
                .Where(wt => wt.WorkerId == workerId)
                .Include(wt => wt.WorkStage)
                .OrderByDescending(wt => wt.WorkDate)
                .ToListAsync();
        }

        public async Task<List<WorkerTask>> GetWorkerTasksByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.WorkerTasks
                .Where(wt => wt.WorkDate >= startDate && wt.WorkDate <= endDate)
                .Include(wt => wt.Worker)
                .Include(wt => wt.WorkStage)
                .OrderByDescending(wt => wt.WorkDate)
                .ToListAsync();
        }

        public async Task<List<WorkerTask>> GetWorkerTasksAsync(int? workerId, int? workStageId, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.WorkerTasks
                .Include(wt => wt.Worker)
                .Include(wt => wt.WorkStage)
                .AsQueryable();

            if (workerId.HasValue)
                query = query.Where(wt => wt.WorkerId == workerId);

            if (workStageId.HasValue)
                query = query.Where(wt => wt.WorkStageId == workStageId);

            if (startDate.HasValue)
                query = query.Where(wt => wt.WorkDate >= startDate);

            if (endDate.HasValue)
                query = query.Where(wt => wt.WorkDate <= endDate);

            return await query.OrderByDescending(wt => wt.WorkDate).ToListAsync();
        }

        public async Task<int> AddWorkerTaskAsync(WorkerTask workerTask)
        {
            workerTask.TotalAmount = workerTask.Quantity * workerTask.UnitPrice;
            _context.WorkerTasks.Add(workerTask);
            await _context.SaveChangesAsync();
            return workerTask.Id;
        }

        public async Task UpdateWorkerTaskAsync(WorkerTask workerTask)
        {
            var existing = await _context.WorkerTasks.FindAsync(workerTask.Id);
            if (existing == null) return;

            existing.WorkerId = workerTask.WorkerId;
            existing.WorkStageId = workerTask.WorkStageId;
            existing.WorkDate = workerTask.WorkDate;
            existing.Quantity = workerTask.Quantity;
            existing.UnitPrice = workerTask.UnitPrice;
            existing.TotalAmount = workerTask.Quantity * workerTask.UnitPrice;
            existing.Notes = workerTask.Notes;
            existing.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteWorkerTaskAsync(int id)
        {
            var workerTask = await _context.WorkerTasks.FindAsync(id);
            if (workerTask != null)
            {
                _context.WorkerTasks.Remove(workerTask);
                await _context.SaveChangesAsync();
            }
        }
    }
}
