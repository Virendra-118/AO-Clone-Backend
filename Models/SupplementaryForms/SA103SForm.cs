using static Tax___Accounts_Module_Clone_Implementation.Models.SA100Return;

namespace Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms
{
    public class SA103SForm : SA100FormBase
    {
        public string description { get; set; } = string.Empty;

        public int postcode { get; set; }

        public string Address { get; set; } = string.Empty;

    }
}
    