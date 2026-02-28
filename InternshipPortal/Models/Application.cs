using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternshipPortal.Models
{
    public class Application
    {
        [Key]
        public int ApplicationId { get; set; }

        [Required]
        public int OpportunityId { get; set; }

        [Required]
        public int StudentId { get; set; }

        public DateTime DateApplied { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        // Navigation properties
        [ForeignKey("OpportunityId")]
        public virtual Opportunity Opportunity { get; set; }

        [ForeignKey("StudentId")]
        public virtual Student Student { get; set; }
    }
}