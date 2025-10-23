using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentInfoAPI_CodeFirst.Models
{
    public class UserNew
    {
        [Key]               // ✅ Add this
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        [NotMapped]
        public string? Password { get; set; }

        public string Role { get; set; }
        public string? MobileNumber { get; set; }
        public string? Address { get; set; }
        public string? Gender { get; set; }
        public string? ProfileImageUrl { get; set; }
        public int? Age { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
