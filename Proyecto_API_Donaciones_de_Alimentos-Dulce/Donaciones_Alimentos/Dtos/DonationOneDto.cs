namespace API_DONACIONES.Dtos
{
    public class DonationOneDto
    {
        public string? Id { get; set; }
        public DonorSelectDto? Donor { get; set; }
        public DateTime DonationDate { get; set; }
        public string? NameFood { get; set; }
        public string? Description { get; set; }
        public int Quantity { get; set; }
        public bool NeedsRefrigeration { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}
