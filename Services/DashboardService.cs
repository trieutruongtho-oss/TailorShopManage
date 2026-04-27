using Microsoft.EntityFrameworkCore;
using TailorShopManage.Data;
using TailorShopManage.Models;

namespace TailorShopManage.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatistic> GetDashboardStatisticsAsync()
        {
            var workers = await _context.Workers.CountAsync();
            var workStages = await _context.WorkStages.CountAsync();
            var tasks = await _context.WorkerTasks.ToListAsync();
            var totalPayment = tasks.Sum(t => t.TotalAmount);
            var averagePayment = workers > 0 ? totalPayment / workers : 0;

            return new DashboardStatistic
            {
                TotalWorkers = workers,
                TotalWorkStages = workStages,
                TotalPayment = totalPayment,
                TotalTasks = tasks.Count,
                AveragePaymentPerWorker = averagePayment,
                TopWorkers = await GetTopWorkersAsync(5),
                MonthlyPayments = await GetMonthlyPaymentsAsync(6)
            };
        }

        public async Task<List<WorkerPaymentStatistic>> GetTopWorkersAsync(int topCount = 10)
        {
            var results = await _context.WorkerTasks
                .Include(wt => wt.Worker)
                .GroupBy(wt => wt.WorkerId)
                .Select(g => new WorkerPaymentStatistic
                {
                    WorkerName = g.FirstOrDefault()!.Worker!.FullName,
                    TotalPayment = g.Sum(wt => wt.TotalAmount),
                    TaskCount = g.Count()
                })
                .OrderByDescending(x => x.TotalPayment)
                .Take(topCount)
                .ToListAsync();

            return results;
        }

        public async Task<List<WorkerMonthlyPayment>> GetMonthlyPaymentsAsync(int months = 6)
        {
            var endDate = DateTime.Now;
            var startDate = endDate.AddMonths(-months);

            var results = await _context.WorkerTasks
                .Where(wt => wt.WorkDate >= startDate && wt.WorkDate <= endDate)
                .GroupBy(wt => new { wt.WorkDate.Year, wt.WorkDate.Month })
                .Select(g => new WorkerMonthlyPayment
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = g.Sum(wt => wt.TotalAmount)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            return results;
        }
    }
}

