using Microsoft.AspNetCore.Mvc;
using API_DONACIONES.Services;
using API_DONACIONES.Dtos;
namespace API_DONACIONES.Controllers
{
    [ApiController]
    [Route("api/donors")]
    public class DonorsController : ControllerBase
    {
        private readonly IDonorService _Donorservice;
        private readonly IDonationService _Donationservice;

        public DonorsController(IDonorService donorService, IDonationService donationService)
        {
            _Donorservice = donorService;
            _Donationservice = donationService;
        }

        [HttpGet("{id}/GetId")]
        public async Task<ActionResult<ResponseDto<DonorWithDonationDto>>> GetOne(string id)
        {
            var response = await _Donorservice.GetOneByIdDonorAsync(id);
            return StatusCode(response.StatusCode, response);
        }


        [HttpGet("{id}/GetDonation")]
        public async Task<ActionResult<ResponseDto<DonationOneDto>>> GetOneDonation(string id)
        {
            var response = await _Donationservice.GetOneByIdDonationAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("PostDonor")]
        public async Task<ActionResult<ResponseDto<DonorDto>>> CreateDonor([FromBody] DonorRequestDto dto)
        {
            var response = await _Donorservice.CreateAsync(dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("{donorId}/PostDonation")]
        public async Task<ActionResult<ResponseDto<DonationDto>>> CreateDonationForDonor(
            string donorId,
            [FromBody] CreateDonationDto dto)
        {
            var response = await _Donationservice.CreateDonationAsync(dto, donorId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{id}/UpdateDonor")]
        public async Task<ActionResult<ResponseDto<DonorDto>>> UpdateDonor(string id, [FromBody] DonorRequestDto dto)
        {
            var response = await _Donorservice.UpdateDonorAsync(id, dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{id}/UpdateDonation")]
        public async Task<ActionResult<ResponseDto<DonationDto>>> UpdateDonation(string id, [FromBody] UpdateDonationDto dto)
        {
            var response = await _Donationservice.UpdateDonationAsync(id, dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("{id}/DeleteDonation")]
        public async Task<ActionResult<ResponseDto<DonationActionResultDto>>> DeleteDonation(string id)
        {
            var response = await _Donationservice.DeleteDonationAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("{id}/DeleteDonor")]
        public async Task<ActionResult<ResponseDto<DonorActionResultDto>>> DeleteDonor(string id)
        {
            var response = await _Donorservice.DeleteDonorAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("AllDonors")]
        public async Task<ActionResult<ResponseDto<List<DonorDto>>>> GetAllDonors()
        {
            var response = await _Donorservice.GetAllDonorAsync();
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("AllDonations")]
        public async Task<ActionResult<ResponseDto<List<DonationDto>>>> GetAllDonations()
        {
            var response = await _Donationservice.GetAllDonationAsync();
            return StatusCode(response.StatusCode, response);
        }
    }
}
