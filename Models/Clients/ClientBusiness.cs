using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Tax___Accounts_Module_Clone_Implementation.Models.Clients
{
    [BsonIgnoreExtraElements]
    public class ClientBusiness
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("BusinessName"), BsonIgnoreIfNull]
        public string BusinessName { get; set; } = string.Empty;

        [BsonElement("Type"), BsonIgnoreIfNull]
        public string BusinessType { get; set; } = string.Empty;

        [BsonElement("Contact"), BsonIgnoreIfNull]
        public string ContactPerson { get; set; } = string.Empty;

        //[BsonElement("Number"), BsonIgnoreIfNull]
        //public string ContactNumber { get; set; } = string.Empty;

        //[BsonElement("Email"), BsonIgnoreIfNull]
        //public string Email { get; set; } = string.Empty;

        // Contact Details

        [BsonElement("FirstName"), BsonIgnoreIfNull]
        public string FirstName { get; set; } = string.Empty;

        [BsonElement("LastName"), BsonIgnoreIfNull]
        public string LastName { get; set; } = string.Empty;

        [BsonElement("PhoneNumber"), BsonIgnoreIfNull]
        public string ContactNumber { get; set; } = string.Empty;

        [BsonElement("ContactEmail"), BsonIgnoreIfNull]
        public string Email { get; set; } = string.Empty;

        [BsonElement("Notes"), BsonIgnoreIfNull]
        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}