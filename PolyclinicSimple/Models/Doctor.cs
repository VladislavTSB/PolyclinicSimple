using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolyclinicSimple.Models
{
    [Table("doctors")]
    public class Doctor
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("specialization")]
        public string Specialization { get; set; } = "";

        [Column("phone")]
        public string? Phone { get; set; }

        [Column("room")]
        public string? Room { get; set; }
    }
}