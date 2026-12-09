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
[Route("api/customer")]
[Produces(MediaTypeNames.Application.Json)]
public class CustomerController : ControllerBase
{
    private readonly ILogger<CustomerController> logger;
    private readonly ICustomerService customerService;
    private readonly IAddressRequestValidator addressRequestValidator;

    public CustomerController(ILogger<CustomerController> logger,
        ICustomerService customerService,
        IAddressRequestValidator addressRequestValidator)
    {
        this.logger = logger;
        this.customerService = customerService;
        this.addressRequestValidator = addressRequestValidator;
    }

    [HttpGet]
    public ActionResult<IEnumerable<CustomerResponseDTO>> GetAll(bool activeOnly)
    {
        IEnumerable<Customer> customers = customerService.GetAll(activeOnly);

        IEnumerable<CustomerResponseDTO> customerResponses =
            customers.Select(customer => customer.ToResponseDTO()!);

        return Ok(customerResponses);
    }

    [HttpGet("{id}")]
    public ActionResult<CustomerResponseDTO> GetById(int id)
    {
        Customer dbCustomer = customerService.GetById(id);
        if(dbCustomer == null)
        {
            return NotFound();
        }

        CustomerResponseDTO customerResponse = dbCustomer.ToResponseDTO()!;

        return Ok(customerResponse);
    }

    [HttpPost]
    public ActionResult<CustomerResponseDTO> Create(CustomerRequestDTO customerRequest)
    {
        if (!addressRequestValidator.DoesOnlyOneMainAddressExist(customerRequest.Addresses))
        {
            return BadRequest("A customer must have at least one address and only one main address");
        }
        if (addressRequestValidator.DoesDuplicatesExist(customerRequest.Addresses))
        {
            return BadRequest("A customer has duplicated addresses");
        }

        Customer customer = customerRequest.ToModel()!;
        Customer dbCustomer = customerService.Create(customer);

        CustomerResponseDTO customerResponse = customer.ToResponseDTO()!;

        return CreatedAtAction(nameof(GetById), new { id = customerResponse.Id }, customerResponse);
    }

    [HttpPatch("{customerId}")]
    public ActionResult<CustomerResponseDTO> Patch(int customerId,
        [FromBody] JsonPatchDocument<Customer> patch)
    {
        if (patch != null)
        {
            Customer customer = this.customerService.GetById(customerId);

            patch.ApplyTo(customer, ModelState);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            this.customerService.Update(customer);


            CustomerResponseDTO customerResponse = customer.ToResponseDTO()!;

            return Ok(customerResponse);
        }
        else
        {
            return BadRequest(ModelState);
        }
    }

    [HttpDelete("{customerId}")]
    public ActionResult Delete(int customerId)
    {
        customerService.Delete(customerId);
        return Ok();
    }
}
