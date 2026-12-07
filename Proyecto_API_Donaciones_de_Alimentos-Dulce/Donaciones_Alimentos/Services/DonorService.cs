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
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;

        public DonorService(DonacionesDbContext context, IConfiguration configuration)
        {
            _contextD = context;
            PAGE_SIZE = configuration.GetValue<int>("PageSize", 10);
            PAGE_SIZE_LIMIT = configuration.GetValue<int>("PageSizeLimit", 100);
        }

        public async Task<ResponseDto<DonorDto>> CreateAsync(DonorRequestDto dto)
        {
            if (!string.IsNullOrEmpty(dto.DNI))
            {
                var donorWithSameDni = await _contextD.Donors.FirstOrDefaultAsync(d => d.DNI == dto.DNI);

                if (donorWithSameDni is not null)
                {
                    return new ResponseDto<DonorDto>
                    {
                        StatusCode = HttpStatusCodess.CONFLICT,
                        Status = false,
                        Message = ResponseMessageConstant.DONOR_DNI_DUPLICATED
                    };
                }
            }

            DonorEntity donorEntity = MappersDonaciones.CreateMapperDonor(dto);

            await _contextD.Donors.AddAsync(donorEntity);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonorDto>
            {
                Status = true,
                StatusCode = HttpStatusCodess.CREATED,
                Message = ResponseMessageConstant.DONOR_CREATED,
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
                    Message = ResponseMessageConstant.DONOR_NOT_FOUND
                };
            }

            return new ResponseDto<DonorWithDonationDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = ResponseMessageConstant.DONOR_FOUND,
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
                    Message = ResponseMessageConstant.DONOR_NOT_FOUND
                };
            }

            var donationOfDonor = await _contextD.Donations.FirstOrDefaultAsync(d => d.DonorId == id);

            if (donationOfDonor is not null)
            {
                return new ResponseDto<DonorActionResultDto>
                {
                    StatusCode = HttpStatusCodess.CONFLICT,
                    Status = false,
                    Message = ResponseMessageConstant.DONOR_HAS_DONATIONS
                };
            }

            _contextD.Donors.Remove(donor);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonorActionResultDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = ResponseMessageConstant.DONOR_DELETED,
                Data = MappersDonaciones.EntityToActionResultDtoDonor(donor)
            };
        }

        public async Task<ResponseDto<PageDto<List<DonorDto>>>> GetAllDonorAsync(
            string searchTerm = "", int page = 1, int pageSize = 10)
        {
            page = page <= 0 ? 1 : page;
            pageSize = Math.Abs(pageSize);

            pageSize = pageSize <= 0 ? PAGE_SIZE : pageSize;
            pageSize = pageSize > PAGE_SIZE_LIMIT ? PAGE_SIZE_LIMIT : pageSize;

            int startIndex = (page - 1) * pageSize;

            IQueryable<DonorEntity> donorQuery = _contextD.Donors;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                donorQuery = donorQuery
                    .Where(d => d.Name!.Contains(searchTerm)
                             || d.DonorType!.Contains(searchTerm)
                             || d.DNI!.Contains(searchTerm));
            }

            int totalItems = await donorQuery.CountAsync();

            var donorEntities = await donorQuery
                .OrderBy(d => d.Name)
                .Skip(startIndex)
                .Take(pageSize)
                .ToListAsync();

            return new ResponseDto<PageDto<List<DonorDto>>>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = ResponseMessageConstant.DONORS_FOUND,
                Data = new PageDto<List<DonorDto>>
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalItems = totalItems,
                    TotalPages = (int)Math.Ceiling((double)totalItems / pageSize),
                    HasNextPage = page < (int)Math.Ceiling((double)totalItems / pageSize),
                    HasPreviousPage = page > 1,
                    Items = donorEntities.Select(MappersDonaciones.EntitytoDtoDonor).ToList()
                }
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
                    Message = ResponseMessageConstant.DONOR_NOT_FOUND
                };
            }

            if (!string.IsNullOrEmpty(dto.DNI))
            {
                var donorWithSameDni = await _contextD.Donors
                    .FirstOrDefaultAsync(d => d.DNI == dto.DNI && d.Id != id);

                if (donorWithSameDni is not null)
                {
                    return new ResponseDto<DonorDto>
                    {
                        StatusCode = HttpStatusCodess.CONFLICT,
                        Status = false,
                        Message = ResponseMessageConstant.DONOR_DNI_DUPLICATED
                    };
                }
            }

            MappersDonaciones.EditMapperDonor(dto, donor);

            _contextD.Donors.Update(donor);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonorDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = ResponseMessageConstant.DONOR_UPDATED,
                Data = MappersDonaciones.EntitytoDtoDonor(donor)
            };
        }
    }
}
