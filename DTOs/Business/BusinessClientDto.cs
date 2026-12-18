namespace Tax___Accounts_Module_Clone_Implementation.DTOs.Business
{
    public class BusinessClientDto
    {
        public string Id { get; set; } = string.Empty;

        public string ClientReference { get; set; } = string.Empty;

        public string BusinessName { get; set; } = string.Empty;

        public string BusinessType { get; set; } = string.Empty;

        // Existing Contact Fields

        public string ContactPerson { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string Notes { get; set; } = string.Empty;

        // New Contact Fields

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Alias { get; set; } = string.Empty;

        public string Designation { get; set; } = string.Empty;

        public string Mode { get; set; } = string.Empty;

        public string PhoneType { get; set; } = "Work";

        public string EmailType { get; set; } = "Work";

        public string ContactMode { get; set; } = "New";

        public string? ExistingContactId { get; set; }

        public string Status { get; set; } = "Active";
    }
}