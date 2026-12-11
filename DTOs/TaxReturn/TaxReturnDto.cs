namespace Tax___Accounts_Module_Clone_Implementation.DTOs.TaxReturn
{
    public class TaxReturnDto
    {
        public int YearId { get; set; }

        public string TaxYear => $"{1999 + YearId}-{YearId}";

        public int RefNo { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}
