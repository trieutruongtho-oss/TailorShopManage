using Microsoft.EntityFrameworkCore;
using TailorShopManage.Data;
using TailorShopManage.Models;

namespace TailorShopManage.Services
{
    public class WorkerService : IWorkerService
    {
        private readonly AppDbContext _context;

        public WorkerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Worker>> GetAllWorkersAsync()
        {
            return await _context.Workers
                .Include(w => w.WorkerTasks)
                .OrderBy(w => w.Code)
                .ToListAsync();
        }

        public async Task<Worker?> GetWorkerByIdAsync(int id)
        {
            return await _context.Workers
                .Include(w => w.WorkerTasks)
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<Worker?> GetWorkerByCodeAsync(string code)
        {
            return await _context.Workers
                .FirstOrDefaultAsync(w => w.Code == code);
        }

        public async Task<List<Worker>> SearchWorkersAsync(string searchTerm)
        {
            var term = searchTerm.ToLower();
            return await _context.Workers
                .Where(w => w.Code.ToLower().Contains(term) ||
                           w.FullName.ToLower().Contains(term) ||
                           w.Phone.Contains(term) ||
                           w.Email.ToLower().Contains(term))
                .OrderBy(w => w.Code)
                .ToListAsync();
        }

        public async Task<int> AddWorkerAsync(Worker worker)
        {
            _context.Workers.Add(worker);
            await _context.SaveChangesAsync();
            return worker.Id;
        }

        public async Task UpdateWorkerAsync(Worker worker)
        {
            worker.UpdatedDate = DateTime.Now;
            _context.Workers.Update(worker);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteWorkerAsync(int id)
        {
            var worker = await _context.Workers.FindAsync(id);
            if (worker != null)
            {
                _context.Workers.Remove(worker);
                await _context.SaveChangesAsync();
            }
        }
    }
}
