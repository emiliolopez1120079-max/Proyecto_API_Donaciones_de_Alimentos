namespace API_DONACIONES.Dtos
{
    public class DonorWithDonationDto
    {
        public DonorDto Donor { get; set; } = null!;
        public List<DonationDto> Donations { get; set; } = new List<DonationDto>();
    }
}
