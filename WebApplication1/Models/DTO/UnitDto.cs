using System.ComponentModel.DataAnnotations;

namespace SpreeXp.API.Models.DTO
{
    public class UnitDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public short  Status { get; set; }
        public bool isActive { get; set; }
        public int? BattlePassId { get; set; } = null;
    }
}
