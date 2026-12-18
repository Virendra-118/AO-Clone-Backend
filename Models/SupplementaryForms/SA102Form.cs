using MongoDB.Bson.Serialization.Attributes;
using static Tax___Accounts_Module_Clone_Implementation.Models.SA100Return;

namespace Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms
{
    public class SA102Form : SA100FormBase
    {
        //public string EmployerName { get; set; } = string.Empty;

        public string EmployerName { get; set; } = string.Empty;
        public int PAYEref { get; set; }

        [BsonElement("box1"), BsonIgnoreIfDefault]
        public decimal Box1 { get; set; }

        [BsonElement("box2"), BsonIgnoreIfDefault]
        public decimal Box2 { get; set; }

        [BsonElement("box3"), BsonIgnoreIfDefault]
        public decimal Box3 { get; set; }

        [BsonElement("box4"), BsonIgnoreIfDefault]

        public decimal Box4 { get; set; }

        [BsonElement("box5"), BsonIgnoreIfDefault]
        public decimal Box5 { get; set; }

        [BsonElement("box6"), BsonIgnoreIfDefault]
        public decimal Box6 { get; set; }

        [BsonElement("box7"), BsonIgnoreIfDefault]
        public decimal Box7 { get; set; }

        [BsonElement("box8"), BsonIgnoreIfDefault]
        public decimal Box8 { get; set; }

        [BsonElement("box9"), BsonIgnoreIfDefault]
        public decimal Box9 { get; set; }

        [BsonElement("box10"), BsonIgnoreIfDefault]
        public decimal Box10 { get; set; }

    }
}
