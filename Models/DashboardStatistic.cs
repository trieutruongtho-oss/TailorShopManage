namespace TailorShopManage.Models
{
    public class DashboardStatistic
    {
        public int TotalWorkers { get; set; }
        public int TotalWorkStages { get; set; }
        public decimal TotalPayment { get; set; }
        public int TotalTasks { get; set; }
        public decimal AveragePaymentPerWorker { get; set; }
        public List<WorkerPaymentStatistic>? TopWorkers { get; set; }
        public List<WorkerMonthlyPayment>? MonthlyPayments { get; set; }
    }
    public class WorkerPaymentStatistic
    {
        public string WorkerName { get; set; } = string.Empty;
        public decimal TotalPayment { get; set; }
        public int TaskCount { get; set; }
    }

    public class WorkerMonthlyPayment
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal TotalAmount { get; set; }
    }

}
