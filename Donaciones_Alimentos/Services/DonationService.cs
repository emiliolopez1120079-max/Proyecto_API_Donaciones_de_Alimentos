using API_DONACIONES.Dtos;
using API_DONACIONES.Codes;
using API_DONACIONES.DataBase;
using API_DONACIONES.Mappers;
using Microsoft.EntityFrameworkCore;
using API_DONACIONES.Entities;

namespace API_DONACIONES.Services
{
    public class DonationService : IDonationService
    {
        private readonly DonacionesDbContext _contextD;

        public DonationService(DonacionesDbContext context)
        {
            _contextD = context;
        }

        public async Task<ResponseDto<DonationOneDto>> GetOneByIdDonationAsync(string id)
        {
            var donationEntity = await _contextD.Donations
                .Include(d => d.Donor)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (donationEntity is null)
            {
                return new ResponseDto<DonationOneDto>
                {
                    StatusCode = HttpStatusCodess.NOT_FOUND,
                    Status = false,
                    Message = "La donación no fue encontrada"
                };
            }

            return new ResponseDto<DonationOneDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = "Donación encontrada",
                Data = MappersDonaciones.EntityToOneDtoDonation(donationEntity)
            };
        }

        public async Task<ResponseDto<DonationDto>> CreateDonationAsync(CreateDonationDto dto, string donorId)
        {
            var donor = await _contextD.Donors.FirstOrDefaultAsync(d => d.Id == donorId);

            if (donor is null)
            {
                return new ResponseDto<DonationDto>
                {
                    StatusCode = HttpStatusCodess.NOT_FOUND,
                    Status = false,
                    Message = "El donante no fue encontrado"
                };
            }

            DonationEntity entity = MappersDonaciones.CreateMapperDonation(dto, donorId);

            _contextD.Donations.Add(entity);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonationDto>
            {
                StatusCode = HttpStatusCodess.CREATED,
                Status = true,
                Message = "Donación registrada correctamente",
                Data = MappersDonaciones.EntitytoDtoDonation(entity)
            };
        }

        public async Task<ResponseDto<DonationActionResultDto>> DeleteDonationAsync(string id)
        {
            var donation = await _contextD.Donations.FirstOrDefaultAsync(c => c.Id == id);

            if (donation is null)
            {
                return new ResponseDto<DonationActionResultDto>
                {
                    StatusCode = HttpStatusCodess.NOT_FOUND,
                    Status = false,
                    Message = "La donación no fue encontrada"
                };
            }

            _contextD.Donations.Remove(donation);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonationActionResultDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = "Donación eliminada correctamente",
                Data = MappersDonaciones.EntityToActionResultDtoDonation(donation)
            };
        }

        public async Task<ResponseDto<List<DonationDto>>> GetAllDonationAsync()
        {
            var donationEntities = await _contextD.Donations
                .OrderBy(d => d.NameFood)
                .ToListAsync();

            return new ResponseDto<List<DonationDto>>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = "Donaciones encontradas",
                Data = donationEntities.Select(MappersDonaciones.EntitytoDtoDonation).ToList()
            };
        }

        public async Task<ResponseDto<DonationDto>> UpdateDonationAsync(string id, UpdateDonationDto dto)
        {
            var donation = await _contextD.Donations.FirstOrDefaultAsync(d => d.Id == id);

            if (donation is null)
            {
                return new ResponseDto<DonationDto>
                {
                    StatusCode = HttpStatusCodess.NOT_FOUND,
                    Status = false,
                    Message = "La donación no fue encontrada"
                };
            }

            MappersDonaciones.EditMapperDonation(dto, donation);

            _contextD.Donations.Update(donation);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonationDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = "Donación actualizada correctamente",
                Data = MappersDonaciones.EntitytoDtoDonation(donation)
            };
        }
    }
}
