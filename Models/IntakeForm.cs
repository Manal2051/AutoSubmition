using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GovAuto.Models
{
    public class IntakeForm
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId UserId { get; set; }

        [BsonElement("status")]
        [BsonRepresentation(BsonType.String)]
        public FormStatus Status { get; set; } = FormStatus.Draft;

        [BsonElement("admin_notes")]
        public string? AdminNotes { get; set; }
        public IntakeFormData Data { get; set; } = new IntakeFormData();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum FormStatus
    {
        Draft,                
        SubmittedForReview,
        Approved,                        
        SubmittedToGov        
    }
}
