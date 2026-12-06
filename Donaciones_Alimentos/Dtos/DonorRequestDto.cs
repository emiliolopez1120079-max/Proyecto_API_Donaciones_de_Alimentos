using System.ComponentModel.DataAnnotations;

namespace API_DONACIONES.Dtos
{
    public class DonorRequestDto
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres")]
        public string? Name { get; set; }

        [StringLength(30, ErrorMessage = "El tipo de donador no puede tener más de 30 caracteres")]
        public string? DonorType { get; set; }

        [StringLength(30, ErrorMessage = "El DNI no puede tener más de 30 caracteres")]
        public string? DNI { get; set; }

        [StringLength(30, ErrorMessage = "El número de contacto no puede tener más de 30 caracteres")]
        public string? ContactNumber { get; set; }

        [StringLength(150, ErrorMessage = "El correo no puede tener más de 150 caracteres")]
        public string? Email { get; set; }
    }
}
