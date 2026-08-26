namespace ORMS.Application.DTO
{
    public class UserDto
    {
        public long UserID { get; set; }
        public string UserName { get; set; }
        public string UserFullname { get; set; }
        public bool IsActive { get; set; }
        public string UserTellerCode { get; set; }
    
        public string Password { get; set; }
    }
}