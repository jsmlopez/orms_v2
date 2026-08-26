namespace ORMS.Application.DTO
{
    public class OrderReceiptDto
    {
        public int OrId { get; set; }
        public string OrBatchNumber { get; set; }
        public long? OrRangeFrom { get; set; }
        public long? OrRangeTo { get; set; }
        public string OrPrefix { get; set; }
        public string OrPostfix { get; set; }
    }
}