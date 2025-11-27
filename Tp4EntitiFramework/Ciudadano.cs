using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tp4EntitiFramework
{
    [Table("Ciudadano")]
    public partial class Ciudadano
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Nombre")]
        [StringLength(50)]
        public string? Nombre { get; set; }

        [Column("FechaNacimiento", TypeName = "datetime")]
        public DateTime? FechaNacimiento { get; set; }
    }
}
