using System.Text;

namespace Tax___Accounts_Module_Clone_Implementation.DTOs.Business
{
    public class BusinessClientDto  
    {
        public string Id { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;

        public string BusinessType { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string ContactPerson { get; set; } = string.Empty;
        
        public string ContactNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
