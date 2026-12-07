using API_DONACIONES.Dtos;
namespace API_DONACIONES.Services
{
    public interface IDonorService
    {
        Task<ResponseDto<DonorWithDonationDto>> GetOneByIdDonorAsync(string id);
        Task<ResponseDto<DonorDto>> CreateAsync(DonorRequestDto dto);
        Task<ResponseDto<DonorActionResultDto>> DeleteDonorAsync(string id);
        Task<ResponseDto<PageDto<List<DonorDto>>>> GetAllDonorAsync(
            string searchTerm = "", int page = 1, int pageSize = 10);
        Task<ResponseDto<DonorDto>> UpdateDonorAsync(string id, DonorRequestDto dto);
    }
}
