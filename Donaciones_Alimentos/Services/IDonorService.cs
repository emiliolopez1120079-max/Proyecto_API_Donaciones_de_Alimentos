using API_DONACIONES.Dtos;
namespace API_DONACIONES.Services
{
    public interface IDonorService
    {
        Task<ResponseDto<DonorWithDonationDto>> GetOneByIdDonorAsync(string id);
        Task<ResponseDto<DonorDto>> CreateAsync(DonorRequestDto dto);
        Task<ResponseDto<DonorActionResultDto>> DeleteDonorAsync(string id);
        Task<ResponseDto<List<DonorDto>>> GetAllDonorAsync();
        Task<ResponseDto<DonorDto>> UpdateDonorAsync(string id, DonorRequestDto dto);
    }
}
