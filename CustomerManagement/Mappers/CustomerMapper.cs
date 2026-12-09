using CustomerManagement.DTOs;
using CustomerManagement.Models;
using System.Diagnostics.CodeAnalysis;

namespace CustomerManagement.Mappers
{
    // Hand-written mapping; replaces the AutoMapper profile with the same behaviour:
    // a null source gives null, and a null address list gives an empty list.
    public static class CustomerMapper
    {
        [return: NotNullIfNotNull(nameof(customer))]
        public static CustomerResponseDTO? ToResponseDTO(this Customer? customer)
        {
            if (customer == null)
            {
                return null;
            }

            return new CustomerResponseDTO
            {
                Id = customer.Id,
                Title = customer.Title,
                Forename = customer.Forename,
                Surname = customer.Surname,
                EmailAddress = customer.EmailAddress,
                MobileNo = customer.MobileNo,
                InActive = customer.InActive,
                Addresses = customer.Addresses.ToResponseDTOs()
            };
        }

        [return: NotNullIfNotNull(nameof(request))]
        public static Customer? ToModel(this CustomerRequestDTO? request)
        {
            if (request == null)
            {
                return null;
            }

            return new Customer
            {
                Title = request.Title,
                Forename = request.Forename,
                Surname = request.Surname,
                EmailAddress = request.EmailAddress,
                MobileNo = request.MobileNo,
                InActive = request.InActive,
                Addresses = request.Addresses.ToModels()
            };
        }
    }
}
