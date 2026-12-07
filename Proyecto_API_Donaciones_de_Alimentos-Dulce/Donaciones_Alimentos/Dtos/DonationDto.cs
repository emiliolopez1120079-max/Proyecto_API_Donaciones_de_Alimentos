namespace API_DONACIONES.Dtos
{
    public class DonationDto
    {
        public string? Id {get; set;}
        public string? DonorId { get; set; }
        public DateTime DonationDate { get; set; }
        public string? NameFood { get; set; }
        public string? Description { get; set; }
        public int Quantity { get; set; }
        public bool NeedsRefrigeration { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}
