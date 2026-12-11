using MongoDB.Bson.Serialization.Attributes;
using static Tax___Accounts_Module_Clone_Implementation.Models.SA100Return;

namespace Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms
{
    public class SA102Form : SA100FormBase
    {
        //public string EmployerName { get; set; } = string.Empty;

        public int PAYEref { get; set; }

        [BsonElement("box1"), BsonIgnoreIfDefault]
        public decimal Box1 { get; set; }

        [BsonElement("box2"), BsonIgnoreIfDefault]
        public decimal Box2 { get; set; }

        [BsonElement("box3"), BsonIgnoreIfDefault]
        public decimal Box3 { get; set; }   
    }
}
