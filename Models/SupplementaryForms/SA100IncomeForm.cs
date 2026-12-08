using MongoDB.Bson.Serialization.Attributes;

namespace Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms
{
   public class SA100IncomeForm
    {
        [BsonElement("box1"), BsonIgnoreIfDefault]
        public decimal box1 { get; set; }

        [BsonElement("box_1"), BsonIgnoreIfDefault]
        public decimal box_1 { get; set; }

        [BsonElement("box3"), BsonIgnoreIfDefault]
        public decimal box3 { get; set; }

        [BsonElement("box4"), BsonIgnoreIfDefault]
        public decimal box4 { get; set; }

        [BsonElement("box4_1"), BsonIgnoreIfDefault]
        public decimal box4_1 { get; set; }

        [BsonElement("box7"), BsonIgnoreIfDefault]
        public decimal box7 { get; set; }

        [BsonElement("box9"), BsonIgnoreIfDefault]
        public decimal box9 { get; set; }

        [BsonElement("box17"), BsonIgnoreIfDefault]
        public decimal box17 { get; set; }

        [BsonElement("box19"), BsonIgnoreIfDefault]
        public decimal box19 { get; set; }

        public decimal? amount { get; set; }
    }       
}
