using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms;
namespace Tax___Accounts_Module_Clone_Implementation.Models
{
    [BsonIgnoreExtraElements]
    public class SA100Return
    {
        public SA100Return(){
            SA100 = new ();
        }
        public SA100Form SA100 { get; set; }

        [BsonIgnoreIfNull]
        public SA102Form SA102 { get; set; }

        [BsonIgnoreIfNull]
        public SA103SForm SA103 { get; set; }
        public enum SA100LoanTypes
        {
            None = 0,
            StudentLoan = 1,
            PostgraduateLoan = 2,
            Both = 3,
        }
    }
}

