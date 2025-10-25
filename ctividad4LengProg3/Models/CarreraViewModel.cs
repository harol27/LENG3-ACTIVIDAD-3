using System.ComponentModel.DataAnnotations;

namespace Actividad4LengProg3.Models
{
    public class CarreraViewModel
    {
        [Required]
        public string Codigo { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        public int CantidadCreditos { get; set; }

        [Required]
        public int CantidadMaterias { get; set; }
    }
}
