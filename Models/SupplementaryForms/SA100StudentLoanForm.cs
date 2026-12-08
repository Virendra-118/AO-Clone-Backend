using MongoDB.Bson.Serialization.Attributes;
using static Tax___Accounts_Module_Clone_Implementation.Models.SA100Return;

namespace Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms
{
    public class SA100StudentLoanForm
    {
        [BsonIgnoreIfNull]
        public string DR_Id { get; set; }

        [BsonElement("box1"), BsonIgnoreIfNull]
        public string Box1 { get; set; }

        [BsonElement("box2"), BsonIgnoreIfDefault]
        public decimal Box2 { get; set; }

        [BsonElement("box3"), BsonIgnoreIfDefault]
        public decimal Box3 { get; set; }

        [BsonElement("loanType"), BsonIgnoreIfDefault]
        public SA100LoanTypes LoanType { get; set; }







    }
}
