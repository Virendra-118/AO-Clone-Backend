using MongoDB.Bson.Serialization.Attributes;

namespace Tax___Accounts_Module_Clone_Implementation.DTOs.SA100
{
    public class CreateSA100ReturnRequest
    {
        public int YearId { get; set; }
        public string Description { get; set; }
        public bool IsSA102 { get; set; }
        public bool IsSA103S { get; set; }
    }
}
