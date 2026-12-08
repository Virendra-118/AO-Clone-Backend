using MongoDB.Bson.Serialization.Attributes;
namespace Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms
{
    public class SA100TaxReliefsForm : SA100FormBase
    {
        [BsonElement("box1")]
        public decimal Box1 { get; set; }

        [BsonElement("box1_1per"), BsonIgnoreIfDefault]
        public decimal Box1_1per { get; set; }

        [BsonElement("box1_1"), BsonIgnoreIfDefault]
        public decimal Box1_1 { get; set; }

        [BsonElement("box2"), BsonIgnoreIfDefault]
        public decimal Box2 { get; set;}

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

        [BsonElement("box13"), BsonIgnoreIfDefault]
        public decimal Box13 { get; set; }

        public decimal? amount { get; set; }




    }
}
