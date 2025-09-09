using System.ComponentModel.DataAnnotations;

namespace MVC_FUTURE_ME_DZ.ViewModels
{
    public class MessageViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Who (email)")]
        public string To { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Topic")]
        public string Subject { get; set; }

        [Required]
        [Display(Name = "Text")]
        public string Body { get; set; }

        [Required]
        [Display(Name = "When")]
        public DateTime ScheduledTime { get; set; }
    }
}
