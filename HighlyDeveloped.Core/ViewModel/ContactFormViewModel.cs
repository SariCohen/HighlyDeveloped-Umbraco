using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HighlyDeveloped.Core.ViewModel
{
    public class ContactFormViewModel
    {
        [Required]
        [MaxLength(80, ErrorMessage ="Please try and limit to 80 characters")]
        public string Name { get; set; }
        [Required]
        [EmailAddress(ErrorMessage ="Plaese enter a valid email address")]
        public string EmailAddress { get; set; }
        [Required]
        [MaxLength(500, ErrorMessage = "Please try and limit your comments to 500 characters")]
        public string Comment { get; set; }

        [MaxLength(225, ErrorMessage = "Please try and limit to 225 characters")]
        public string Subject { get; set; }
        public string RecaptchaSiteKey { get; set; }

    }
}
