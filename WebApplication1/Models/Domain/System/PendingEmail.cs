using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpreeXp.API.Models.Domain
{
    [Table("pending_email")]
    public class PendingEmail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public bool BeingSent { get; set; }

        [Required]
        public bool Sent { get; set; }

        [Required]
        [StringLength(255)] 
        public string Recipient { get; set; }

        [StringLength(255)]
        public string Cc { get; set; }

        [StringLength(255)] 
        public string SentFrom { get; set; }

        [Required]
        [StringLength(255)] 
        public string Subject { get; set; }

        [Required]
        public string Body { get; set; }

        public bool Deleted { get; set; }

        public byte[] Attachment { get; set; } // Assuming attachment is stored as binary data

        [StringLength(255)] 
        public string LastEditBy { get; set; }

        public DateTime? LastEditDate { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
