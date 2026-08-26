using ORMS.Domain.Entities;

namespace ORMS.Application.DTO
{
    public class OrderReceiptDetailDto
    {
        public int OrDetId { get; set; }
        public int OrId { get; set; }
        public string OrDetNumber { get; set; }
        public OrDetStatus Status { get; set; }
        public string StatusText => Status == OrDetStatus.Available ? "Available" : "Used";
    }
}