using API_DONACIONES.Dtos;

namespace API_DONACIONES.Services
{
    public interface IDonationService
    {
        Task<ResponseDto<DonationOneDto>> GetOneByIdDonationAsync(string id);
        Task<ResponseDto<DonationDto>> CreateDonationAsync(CreateDonationDto dto, string donorId);
        Task<ResponseDto<DonationActionResultDto>> DeleteDonationAsync(string id);
        Task<ResponseDto<List<DonationDto>>> GetAllDonationAsync();
        Task<ResponseDto<DonationDto>> UpdateDonationAsync(string id, UpdateDonationDto dto);
    }
}
