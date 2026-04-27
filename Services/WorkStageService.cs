using Microsoft.EntityFrameworkCore;
using TailorShopManage.Data;
using TailorShopManage.Models;

namespace TailorShopManage.Services
{
    public class WorkStageService : IWorkStageService
    {
        private readonly AppDbContext _context;

        public WorkStageService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<WorkStage>> GetAllWorkStagesAsync()
        {
            return await _context.WorkStages
                .Where(ws => ws.IsActive)
                .OrderBy(ws => ws.Code)
                .ToListAsync();
        }

        public async Task<WorkStage?> GetWorkStageByIdAsync(int id)
        {
            return await _context.WorkStages.FindAsync(id);
        }

        public async Task<List<WorkStage>> SearchWorkStagesAsync(string searchTerm)
        {
            var term = searchTerm.ToLower();
            return await _context.WorkStages
                .Where(ws => ws.IsActive &&
                           (ws.Code.ToLower().Contains(term) ||
                            ws.StageName.ToLower().Contains(term)))
                .OrderBy(ws => ws.Code)
                .ToListAsync();
        }

        public async Task<int> AddWorkStageAsync(WorkStage workStage)
        {
            _context.WorkStages.Add(workStage);
            await _context.SaveChangesAsync();
            return workStage.Id;
        }

        public async Task UpdateWorkStageAsync(WorkStage workStage)
        {
            workStage.UpdatedDate = DateTime.Now;
            _context.WorkStages.Update(workStage);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteWorkStageAsync(int id)
        {
            var workStage = await _context.WorkStages.FindAsync(id);
            if (workStage != null)
            {
                workStage.IsActive = false;
                _context.WorkStages.Update(workStage);
                await _context.SaveChangesAsync();
            }
        }
    }
}
