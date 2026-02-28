using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static System.Net.Mime.MediaTypeNames;

namespace InternshipPortal.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20)]
        public string Phone { get; set; }

        [StringLength(500)]
        public string Skills { get; set; }

        [StringLength(1000)]
        public string Bio { get; set; }

        [StringLength(255)]
        public string ProfilePicture { get; set; }

        [StringLength(255)]
        public string CNICFrontImage { get; set; }

        [StringLength(255)]
        public string CNICBackImage { get; set; }

        // NEW: Resume/CV Field
        [StringLength(255)]
        public string ResumePath { get; set; }

        public bool IsApproved { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Application> Applications { get; set; }
    }
}