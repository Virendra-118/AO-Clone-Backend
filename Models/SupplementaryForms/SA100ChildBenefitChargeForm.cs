using MongoDB.Bson.Serialization.Attributes;

namespace Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms
{
    public class SA100ChildBenefitChargeForm
    {
        [BsonIgnoreIfNull]

        public string DR_Id { get; set; }

        [BsonElement("box1"), BsonIgnoreIfDefault]
        public decimal Box1 { get; set; }

        [BsonElement("box2"), BsonIgnoreIfDefault]
        public decimal Box2 { get; set; }

        [BsonElement("box3"), BsonIgnoreIfDefault]
        public decimal Box3 { get; set; }

        public decimal? amount { get; set; }
    }
}
