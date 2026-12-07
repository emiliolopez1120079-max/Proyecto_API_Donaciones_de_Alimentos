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
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;

        public DonationService(DonacionesDbContext context, IConfiguration configuration)
        {
            _contextD = context;
            PAGE_SIZE = configuration.GetValue<int>("PageSize", 10);
            PAGE_SIZE_LIMIT = configuration.GetValue<int>("PageSizeLimit", 100);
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
                    Message = ResponseMessageConstant.DONATION_NOT_FOUND
                };
            }

            return new ResponseDto<DonationOneDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = ResponseMessageConstant.DONATION_FOUND,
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
                    Message = ResponseMessageConstant.DONOR_NOT_FOUND
                };
            }

            if (dto.Quantity <= 0)
            {
                return new ResponseDto<DonationDto>
                {
                    StatusCode = HttpStatusCodess.BAD_REQUEST,
                    Status = false,
                    Message = ResponseMessageConstant.DONATION_INVALID_QUANTITY
                };
            }

            if (dto.ExpirationDate.HasValue && dto.ExpirationDate.Value.Date < DateTime.Today)
            {
                return new ResponseDto<DonationDto>
                {
                    StatusCode = HttpStatusCodess.BAD_REQUEST,
                    Status = false,
                    Message = ResponseMessageConstant.DONATION_ALREADY_EXPIRED
                };
            }

            DonationEntity entity = MappersDonaciones.CreateMapperDonation(dto, donorId);

            _contextD.Donations.Add(entity);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonationDto>
            {
                StatusCode = HttpStatusCodess.CREATED,
                Status = true,
                Message = ResponseMessageConstant.DONATION_CREATED,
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
                    Message = ResponseMessageConstant.DONATION_NOT_FOUND
                };
            }

            _contextD.Donations.Remove(donation);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonationActionResultDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = ResponseMessageConstant.DONATION_DELETED,
                Data = MappersDonaciones.EntityToActionResultDtoDonation(donation)
            };
        }

        public async Task<ResponseDto<PageDto<List<DonationListDto>>>> GetAllDonationAsync(
            string searchTerm = "", int page = 1, int pageSize = 10)
        {
            page = page <= 0 ? 1 : page;
            pageSize = Math.Abs(pageSize);

            pageSize = pageSize <= 0 ? PAGE_SIZE : pageSize;
            pageSize = pageSize > PAGE_SIZE_LIMIT ? PAGE_SIZE_LIMIT : pageSize;

            int startIndex = (page - 1) * pageSize;

            IQueryable<DonationEntity> donationQuery = _contextD.Donations.Include(d => d.Donor);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                donationQuery = donationQuery
                    .Where(d => d.NameFood!.Contains(searchTerm)
                             || d.Description!.Contains(searchTerm)
                             || d.Donor!.Name!.Contains(searchTerm));
            }

            int totalItems = await donationQuery.CountAsync();

            var donationEntities = await donationQuery
                .OrderBy(d => d.NameFood)
                .Skip(startIndex)
                .Take(pageSize)
                .ToListAsync();

            return new ResponseDto<PageDto<List<DonationListDto>>>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = ResponseMessageConstant.DONATIONS_FOUND,
                Data = new PageDto<List<DonationListDto>>
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalItems = totalItems,
                    TotalPages = (int)Math.Ceiling((double)totalItems / pageSize),
                    HasNextPage = page < (int)Math.Ceiling((double)totalItems / pageSize),
                    HasPreviousPage = page > 1,
                    Items = MappersDonaciones.ListEntityToListDtoDonation(donationEntities)
                }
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
                    Message = ResponseMessageConstant.DONATION_NOT_FOUND
                };
            }

            if (dto.Quantity <= 0)
            {
                return new ResponseDto<DonationDto>
                {
                    StatusCode = HttpStatusCodess.BAD_REQUEST,
                    Status = false,
                    Message = ResponseMessageConstant.DONATION_INVALID_QUANTITY
                };
            }

            DateTime donationDate = dto.DonationDate ?? donation.DonationDate;

            if (dto.ExpirationDate.HasValue && dto.ExpirationDate.Value.Date < donationDate.Date)
            {
                return new ResponseDto<DonationDto>
                {
                    StatusCode = HttpStatusCodess.BAD_REQUEST,
                    Status = false,
                    Message = ResponseMessageConstant.DONATION_EXPIRATION_BEFORE_DATE
                };
            }

            MappersDonaciones.EditMapperDonation(dto, donation);

            _contextD.Donations.Update(donation);
            await _contextD.SaveChangesAsync();

            return new ResponseDto<DonationDto>
            {
                StatusCode = HttpStatusCodess.OK,
                Status = true,
                Message = ResponseMessageConstant.DONATION_UPDATED,
                Data = MappersDonaciones.EntitytoDtoDonation(donation)
            };
        }
    }
}
