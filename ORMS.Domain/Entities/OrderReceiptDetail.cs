namespace ORMS.Domain.Entities
{
    public enum OrDetStatus
    {
        Available = 1,
        Used = 2
    }

    public class OrderReceiptDetail
    {
        public int OrDetId { get; set; }
        public int OrId { get; set; }
        public string OrDetNumber { get; set; }
        public int OrDetstatus { get; set; } // raw DB value — stays an int, matches the SQLite column type
    }
}