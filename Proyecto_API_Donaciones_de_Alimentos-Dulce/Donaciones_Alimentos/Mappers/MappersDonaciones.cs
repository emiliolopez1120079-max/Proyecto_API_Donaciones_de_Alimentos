using API_DONACIONES.Entities;
using API_DONACIONES.Dtos;
namespace API_DONACIONES.Mappers
{
    public class MappersDonaciones
    {
        public static DonorEntity CreateMapperDonor(DonorRequestDto dto)
        {
            return new DonorEntity
            {
                Id = Guid.NewGuid().ToString(),
                DonorType = dto.DonorType,
                Name = dto.Name,
                DNI = dto.DNI,
                ContactNumber = dto.ContactNumber,
                Email = dto.Email,
                CreateDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            };
        }

        public static DonorEntity EditMapperDonor(DonorRequestDto dto, DonorEntity entity)
        {
            entity.DonorType = dto.DonorType;
            entity.Name = dto.Name;
            entity.DNI = dto.DNI;
            entity.ContactNumber = dto.ContactNumber;
            entity.Email = dto.Email;
            entity.ModifiedDate = DateTime.Now;

            return entity;
        }

        public static DonorDto EntitytoDtoDonor(DonorEntity convertir)
        {
            return new DonorDto
            {
                Id = convertir.Id,
                DonorType = convertir.DonorType,
                Name = convertir.Name,
                DNI = convertir.DNI,
                ContactNumber = convertir.ContactNumber,
                Email = convertir.Email
            };
        }

        public static DonorSelectDto EntityToSelectDtoDonor(DonorEntity entity)
        {
            return new DonorSelectDto
            {
                Id = entity.Id,
                Name = entity.Name
            };
        }

        public static DonorWithDonationDto EntityToWithDonationDtoDonor(DonorEntity entity)
        {
            var donations = entity.Donations ?? new List<DonationEntity>();

            return new DonorWithDonationDto
            {
                Donor = EntitytoDtoDonor(entity),
                Donations = donations.Select(EntitytoDtoDonation).ToList()
            };
        }

        public static DonorActionResultDto EntityToActionResultDtoDonor(DonorEntity entity)
        {
            return new DonorActionResultDto { Id = entity.Id };
        }

        public static DonationEntity CreateMapperDonation(CreateDonationDto dto, string donorId)
        {
            return new DonationEntity
            {
                Id = Guid.NewGuid().ToString(),
                DonorId = donorId,
                DonationDate = DateTime.Now,
                NameFood = dto.NameFood,
                Description = dto.Description,
                Quantity = dto.Quantity,
                NeedsRefrigeration = dto.NeedsRefrigeration,
                ExpirationDate = dto.ExpirationDate,
                CreateDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            };
        }

        public static DonationEntity EditMapperDonation(UpdateDonationDto dto, DonationEntity entity)
        {
            entity.NameFood = dto.NameFood;
            entity.Description = dto.Description;
            entity.Quantity = dto.Quantity;
            entity.NeedsRefrigeration = dto.NeedsRefrigeration;
            entity.ExpirationDate = dto.ExpirationDate;
            entity.DonationDate = dto.DonationDate ?? entity.DonationDate;
            entity.ModifiedDate = DateTime.Now;

            return entity;
        }

        public static DonationDto EntitytoDtoDonation(DonationEntity convertir)
        {
            return new DonationDto
            {
                Id = convertir.Id,
                DonorId = convertir.DonorId,
                DonationDate = convertir.DonationDate,
                NameFood = convertir.NameFood,
                Description = convertir.Description,
                Quantity = convertir.Quantity,
                NeedsRefrigeration = convertir.NeedsRefrigeration,
                ExpirationDate = convertir.ExpirationDate
            };
        }

        public static DonationOneDto EntityToOneDtoDonation(DonationEntity entity)
        {
            return new DonationOneDto
            {
                Id = entity.Id,
                Donor = entity.Donor is null ? null : EntityToSelectDtoDonor(entity.Donor),
                DonationDate = entity.DonationDate,
                NameFood = entity.NameFood,
                Description = entity.Description,
                Quantity = entity.Quantity,
                NeedsRefrigeration = entity.NeedsRefrigeration,
                ExpirationDate = entity.ExpirationDate
            };
        }

        public static List<DonationListDto> ListEntityToListDtoDonation(List<DonationEntity> entities)
        {
            return entities.Select(entity => new DonationListDto
            {
                Id = entity.Id,
                DonorName = entity.Donor?.Name,
                NameFood = entity.NameFood,
                Quantity = entity.Quantity,
                DonationDate = entity.DonationDate,
                ExpirationDate = entity.ExpirationDate
            }).ToList();
        }

        public static DonationActionResultDto EntityToActionResultDtoDonation(DonationEntity entity)
        {
            return new DonationActionResultDto { Id = entity.Id };
        }
    }
}
