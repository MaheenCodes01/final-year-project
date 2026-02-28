using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Net.Mime.MediaTypeNames;

namespace InternshipPortal.Models
{
    public class Opportunity
    {
        [Key]
        public int OpportunityId { get; set; }

        [Required]
        public int EmployerId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Type is required")]
        [StringLength(50)]
        public string Type { get; set; } // Internship or Freelancing

        [Required(ErrorMessage = "Nature is required")]
        [StringLength(50)]
        public string Nature { get; set; } // Paid or Unpaid

        [Required(ErrorMessage = "Mode is required")]
        [StringLength(50)]
        public string Mode { get; set; } // Online or Offline

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Stipend { get; set; }

        [StringLength(100)]
        public string Duration { get; set; }

        public DateTime PostedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Navigation properties
        [ForeignKey("EmployerId")]
        public virtual Employer Employer { get; set; }

        public virtual ICollection<Application> Applications { get; set; }
    }
}