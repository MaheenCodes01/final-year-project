using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InternshipPortal.Models
{
    public class Employer
    {
        [Key]
        public int EmployerId { get; set; }

        [Required(ErrorMessage = "Company name is required")]
        [StringLength(200)]
        public string CompanyName { get; set; }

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

        [StringLength(1000)]
        public string About { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(255)]
        public string CompanyLogo { get; set; }

        [StringLength(255)]
        public string CompanyRegistrationDocument { get; set; }

        public bool IsApproved { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Opportunity> Opportunities { get; set; }
    }
}