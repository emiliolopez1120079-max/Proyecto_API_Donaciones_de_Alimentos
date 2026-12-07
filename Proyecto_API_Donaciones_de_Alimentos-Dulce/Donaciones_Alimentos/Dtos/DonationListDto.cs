namespace API_DONACIONES.Dtos
{
    public class DonationListDto
    {
        public string? Id { get; set; }
        public string? DonorName { get; set; }
        public string? NameFood { get; set; }
        public int Quantity { get; set; }
        public DateTime DonationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}
