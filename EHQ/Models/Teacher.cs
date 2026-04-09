using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EHQ.Models
{
    public class Teacher
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; } // Changed from int to string

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        public string? Gender { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }

        [Required]
        public string Password { get; set; } = string.Empty;

        public int Age { get; set; }
        public string? Cv { get; set; }
        public string? Experience { get; set; }
        public string? Description { get; set; }
        public string? SubjectSpecialty { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal TotalAmount { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Remaining { get; set; }

        public string? Package { get; set; }
    }
}