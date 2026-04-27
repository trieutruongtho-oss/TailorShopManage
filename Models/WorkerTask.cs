namespace TailorShopManage.Models
{
    public class WorkerTask
    {
        public int Id { get; set; }
        public int WorkerId { get; set; }
        public int WorkStageId { get; set; }
        public DateTime WorkDate { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public string Notes { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }

        // Navigation properties
        public Worker? Worker { get; set; }
        public WorkStage? WorkStage { get; set; }
    }
}
