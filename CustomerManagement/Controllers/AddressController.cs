using System.Collections;
using System.Net.Mime;
using CustomerManagement.DTOs;
using CustomerManagement.Mappers;
using CustomerManagement.Models;
using CustomerManagement.Services;
using CustomerManagement.Validators;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagement.Controllers;

[ApiController]
[Route("api/customer/{customerId}/address")]
[Produces(MediaTypeNames.Application.Json)]
public class AddressController : ControllerBase
{
    private readonly ILogger<AddressController> logger;
    private readonly IAddressService addressService;

    public AddressController(ILogger<AddressController> logger,
        IAddressService addressService)
    {
        this.logger = logger;
        this.addressService = addressService;
    }

    public ActionResult<List<AddressResponseDTO>> GetAllByCustomerId(int customerId)
    {
        IEnumerable<Address> addresses = addressService.GetAllByCustomerId(customerId);
        if (addresses == null)
        {
            return NotFound();
        }

        List<AddressResponseDTO> addressResponseDTOs =
            addresses.Select(address => address.ToResponseDTO()!)
            .ToList();

        return Ok(addressResponseDTOs);
    }

    [HttpGet("{addressId}")]
    public ActionResult<AddressResponseDTO> GetById(int customerId, int addressId)
    {
        Address dbAddress = addressService.GetById(customerId, addressId);
        if (dbAddress == null)
        {
            return NotFound();
        }

        AddressResponseDTO addressResponse = dbAddress.ToResponseDTO()!;

        return Ok(addressResponse);
    }

    [HttpGet("main")]
    public ActionResult<AddressResponseDTO> GetMainAddress(int customerId)
    {
        Address dbAddress = addressService.GetMainAddress(customerId);
        if (dbAddress == null)
        {
            return NotFound();
        }

        AddressResponseDTO addressResponse = dbAddress.ToResponseDTO()!;

        return Ok(addressResponse);
    }

    [HttpPost]
    public ActionResult<CustomerResponseDTO> Create(int customerId, AddressRequestDTO addressRequest)
    {
        Address address = addressRequest.ToModel()!;
        Address dbAddress = addressService.Create(customerId, address);

        AddressResponseDTO addressResponse = dbAddress.ToResponseDTO()!;

        return CreatedAtAction(nameof(GetById), new { customerId = customerId, addressId = addressResponse.Id }, addressResponse);
    }

    [HttpPatch("{addressId}")]
    public ActionResult<CustomerResponseDTO> Patch(int customerId, int addressId,
        [FromBody] JsonPatchDocument<Address> patch)
    {
        if (patch != null)
        {
            Address address = this.addressService.GetById(customerId, addressId);

            patch.ApplyTo(address, ModelState);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            this.addressService.UpdateMainAddress(customerId, address);

            AddressResponseDTO addressResponse = address.ToResponseDTO()!;

            return Ok(addressResponse);
        }
        else
        {
            return BadRequest(ModelState);
        }
    }

    [HttpDelete("{addressId}")]
    public ActionResult Delete(int customerId, int addressId)
    {
        addressService.Delete(customerId, addressId);
        return Ok();
    }
}
