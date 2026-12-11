using MongoDB.Bson.Serialization.Attributes;

namespace Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms
{
    public class SA100FormBase
    {
        [BsonIgnoreIfDefault]
        [BsonElement("id")]
        public int Id { get; set; }

        [BsonElement("name"), BsonIgnoreIfNull]
        public string Name { get; set; }

        [BsonElement("utr"), BsonIgnoreIfNull]
        public string UTR { get; set; }

        [BsonElement("deleted"), BsonIgnoreIfDefault]
        public bool IsDeleted { get; set; }

        [BsonElement("docId"), BsonIgnoreIfNull]
        public string DocId { get; set; }

        [BsonIgnoreIfNull]
        public string DR_Id { get; set; }

    }
}