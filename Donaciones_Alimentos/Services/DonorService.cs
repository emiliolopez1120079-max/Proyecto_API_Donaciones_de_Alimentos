using API_DONACIONES.DataBase;
using API_DONACIONES.Dtos;
using Microsoft.EntityFrameworkCore;
using API_DONACIONES.Entities;
using API_DONACIONES.Codes;
using API_DONACIONES.Mappers;

namespace API_DONACIONES.Services
{
    public class DonorService : IDonorService
    {
        private readonly DonacionesDbContext _contextD;

        public DonorService(DonacionesDbContext context)
        {
            _contextD = context;
        }

        public async Task<ResponseDto<DonorDto>> CreateAsync(DonorRequestDto dto)
        {
            DonorEntity donorEntity = MappersDonaciones.CreateMapperDonor(dto);

            await _contextD.Donors.AddAsync(donorEntity);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonorDto>
            {
                Status = true,
                StatusCode = HttpStatusCodess.CREATED,
                Message = "Donante creado exitosamente",
                Data = MappersDonaciones.EntitytoDtoDonor(donorEntity)
            };
        }

        public async Task<ResponseDto<DonorWithDonationDto>> GetOneByIdDonorAsync(string id)
        {
            var donorEntity = await _contextD.Donors
                .Include(d => d.Donations)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (donorEntity is null)
            {
                return new ResponseDto<DonorWithDonationDto>
                {
                    StatusCode = HttpStatusCodess.NOT_FOUND,
                    Status = false,
                    Message = "El donante no fue encontrado"
                };
            }

            return new ResponseDto<DonorWithDonationDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = "Donante encontrado",
                Data = MappersDonaciones.EntityToWithDonationDtoDonor(donorEntity)
            };
        }

        public async Task<ResponseDto<DonorActionResultDto>> DeleteDonorAsync(string id)
        {
            var donor = await _contextD.Donors.FirstOrDefaultAsync(c => c.Id == id);

            if (donor is null)
            {
                return new ResponseDto<DonorActionResultDto>
                {
                    StatusCode = HttpStatusCodess.NOT_FOUND,
                    Status = false,
                    Message = "El donante no fue encontrado"
                };
            }

            _contextD.Donors.Remove(donor);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonorActionResultDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = "Donante eliminado correctamente",
                Data = MappersDonaciones.EntityToActionResultDtoDonor(donor)
            };
        }

        public async Task<ResponseDto<List<DonorDto>>> GetAllDonorAsync()
        {
            var donorEntities = await _contextD.Donors
                .OrderBy(d => d.Name)
                .ToListAsync();

            return new ResponseDto<List<DonorDto>>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = "Donantes encontrados",
                Data = donorEntities.Select(MappersDonaciones.EntitytoDtoDonor).ToList()
            };
        }

        public async Task<ResponseDto<DonorDto>> UpdateDonorAsync(string id, DonorRequestDto dto)
        {
            var donor = await _contextD.Donors.FirstOrDefaultAsync(d => d.Id == id);

            if (donor is null)
            {
                return new ResponseDto<DonorDto>
                {
                    StatusCode = HttpStatusCodess.NOT_FOUND,
                    Status = false,
                    Message = "El donante no fue encontrado"
                };
            }

            MappersDonaciones.EditMapperDonor(dto, donor);

            _contextD.Donors.Update(donor);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonorDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = "Donante actualizado correctamente",
                Data = MappersDonaciones.EntitytoDtoDonor(donor)
            };
        }
    }
}
