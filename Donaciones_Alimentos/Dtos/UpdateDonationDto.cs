using System.ComponentModel.DataAnnotations;

namespace API_DONACIONES.Dtos
{
    public class UpdateDonationDto
    {
        [Required(ErrorMessage = "El nombre de la comida es requerido")]
        [StringLength(100, ErrorMessage = "El nombre de la comida no puede superar los 100 caracteres")]
        public string? NameFood { get; set; }

        [Required(ErrorMessage = "La descripción del alimento es obligatoria")]
        [StringLength(100, ErrorMessage = "La descripción no puede superar los 100 caracteres")]
        public string? Description { get; set; }

        public int Quantity { get; set; }

        [Required(ErrorMessage = "Debe indicar si necesita o no refrigeración")]
        public bool NeedsRefrigeration { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public DateTime? DonationDate { get; set; }
    }
}
