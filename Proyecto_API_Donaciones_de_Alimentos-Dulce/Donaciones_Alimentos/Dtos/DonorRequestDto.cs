using System.ComponentModel.DataAnnotations;
using API_DONACIONES.Validations;

namespace API_DONACIONES.Dtos
{
    public class DonorRequestDto
    {
        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El {0} es requerido")]
        [StringLength(50, ErrorMessage = "El {0} no puede tener más de {1} caracteres")]
        public string? Name { get; set; }

        [Display(Name = "Tipo de donador")]
        [StringLength(30, ErrorMessage = "El {0} no puede tener más de {1} caracteres")]
        public string? DonorType { get; set; }

        [DNI]
        [Display(Name = "DNI (Documento Nacional de Identidad)")]
        public string? DNI { get; set; }

        [Display(Name = "Número de contacto")]
        [StringLength(30, ErrorMessage = "El {0} no puede tener más de {1} caracteres")]
        public string? ContactNumber { get; set; }

        [Display(Name = "Correo electrónico")]
        [StringLength(150, ErrorMessage = "El {0} no puede tener más de {1} caracteres")]
        public string? Email { get; set; }
    }
}
