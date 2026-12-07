namespace API_DONACIONES.Dtos
{
    public class UpdateDonationDto : CreateDonationDto
    {
        public DateTime? DonationDate { get; set; }
    }
}
