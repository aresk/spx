using Newtonsoft.Json.Linq;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.Domain
{
    public class PersonItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Foreign Key for Person
        public int PersonId { get; set; }

        // Navigation Property
        [ForeignKey(nameof(PersonId))]
        public virtual Person Person { get; set; }

        public int? ItemId { get; set; }

        // Navigation Property for Parent Item
        [ForeignKey(nameof(ItemId))]


        [StringLength(1000)] // Adjust length based on expected JSON size
        public string DetailJson { get; set; }

        public bool IsConsumed { get; set; }

        // Foreign Key for Parent Item
        public int? ParentItemId { get; set; }

        // Navigation Property for Parent Item
        [ForeignKey(nameof(ParentItemId))]
        public virtual PersonItem ParentItem { get; set; }

        public short Size { get; set; }
        public short CoinValue { get; set; }
    }
}
