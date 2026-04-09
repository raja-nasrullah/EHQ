using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EHQ.Models
{
    public class Student
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; } // Changed from int to string for MongoDB

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        public string? Class { get; set; }
        public string? Board { get; set; }
        public string? Package { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string Password { get; set; } = string.Empty;

        [Phone]
        public string? ContactNumber { get; set; }

        public string? Gender { get; set; }

        [Display(Name = "Amount Paid")]
        [BsonRepresentation(BsonType.Decimal128)] // Ensures decimal precision in Mongo
        public decimal AmountPaid { get; set; }

        [Display(Name = "Remaining Balance")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal RemainingBalance { get; set; }

        public int Age { get; set; }
        public int TotalSession { get; set; }
        public int RemainingSession { get; set; }
    }
}