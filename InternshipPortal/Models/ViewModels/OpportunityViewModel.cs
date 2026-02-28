using System.ComponentModel.DataAnnotations;

namespace InternshipPortal.Models.ViewModels
{
    public class OpportunityViewModel
    {
        public int OpportunityId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Type is required")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Nature is required")]
        public string Nature { get; set; }

        [Required(ErrorMessage = "Mode is required")]
        public string Mode { get; set; }

        [Display(Name = "Stipend (if applicable)")]
        public decimal? Stipend { get; set; }

        [Required(ErrorMessage = "Duration is required")]
        public string Duration { get; set; }
    }
}