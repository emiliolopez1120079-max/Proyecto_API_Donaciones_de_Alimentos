using System.ComponentModel.DataAnnotations;

namespace API_DONACIONES.Dtos
{
    public class CreateDonationDto
    {
        [Display(Name = "Nombre de la comida")]
        [Required(ErrorMessage = "El {0} es requerido")]
        [StringLength(100, ErrorMessage = "El {0} no puede superar los {1} caracteres")]
        public string? NameFood { get; set; }

        [Display(Name = "Descripción")]
        [Required(ErrorMessage = "La {0} del alimento es obligatoria")]
        [StringLength(100, ErrorMessage = "La {0} no puede superar los {1} caracteres")]
        public string? Description { get; set; }

        [Display(Name = "Cantidad")]
        public int Quantity { get; set; }

        [Display(Name = "Refrigeración")]
        [Required(ErrorMessage = "Debe indicar si necesita o no {0}")]
        public bool NeedsRefrigeration { get; set; }

        [Display(Name = "Fecha de vencimiento")]
        public DateTime? ExpirationDate { get; set; }
    }
}
