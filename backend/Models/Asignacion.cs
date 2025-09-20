using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class Asignacion
    {
        [Key]
        public int AsignacionId { get; set; }

        [Required]
        public int NinoId { get; set; }

        [Required]
        public int CuidadorId { get; set; }

        [Required]
        public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(NinoId))]
        public Nino Nino { get; set; }

        [ForeignKey(nameof(CuidadorId))]
        public Cuidador Cuidador { get; set; }
    }
}

