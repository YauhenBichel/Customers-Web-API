using CustomerManagement.DTOs;
using CustomerManagement.Models;
using System.Diagnostics.CodeAnalysis;

namespace CustomerManagement.Mappers
{
    // Hand-written mapping; replaces the AutoMapper profile with the same behaviour:
    // a null source gives null, and a null list gives an empty list.
    public static class AddressMapper
    {
        [return: NotNullIfNotNull(nameof(address))]
        public static AddressResponseDTO? ToResponseDTO(this Address? address)
        {
            if (address == null)
            {
                return null;
            }

            return new AddressResponseDTO
            {
                Id = address.Id,
                AddressLine1 = address.AddressLine1,
                AddressLine2 = address.AddressLine2,
                Town = address.Town,
                Country = address.Country,
                Postcode = address.Postcode,
                IsMain = address.IsMain
            };
        }

        [return: NotNullIfNotNull(nameof(request))]
        public static Address? ToModel(this AddressRequestDTO? request)
        {
            if (request == null)
            {
                return null;
            }

            return new Address
            {
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                Town = request.Town,
                Country = request.Country,
                Postcode = request.Postcode,
                IsMain = request.IsMain
            };
        }

        public static List<AddressResponseDTO> ToResponseDTOs(this IEnumerable<Address>? addresses) =>
            addresses?.Select(address => address.ToResponseDTO()).ToList() ?? new List<AddressResponseDTO>();

        public static List<Address> ToModels(this IEnumerable<AddressRequestDTO>? requests) =>
            requests?.Select(request => request.ToModel()).ToList() ?? new List<Address>();
    }
}
