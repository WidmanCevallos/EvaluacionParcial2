using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace backend.Models
{
    public class Nino
    {
        [Key]
        public int NinoId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; }

        [Required]
        [MaxLength(50)]
        public string Apellido { get; set; }

        [Required]
        public DateTime FechaNacimiento { get; set; }

        [MaxLength(250)]
        public string Alergias { get; set; }

        [JsonIgnore] 
        public ICollection<Asignacion> Asignaciones { get; set; }
    }
}

