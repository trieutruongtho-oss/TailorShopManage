namespace TailorShopManage.Models
{
    public class WorkStage
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string StageName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }

        // Navigation property
        public ICollection<WorkerTask>? WorkerTasks { get; set; }
    }
}
