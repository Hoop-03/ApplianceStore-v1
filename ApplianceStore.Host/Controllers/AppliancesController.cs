using ApplianceStore.BL.Interfaces;
using ApplianceStore.Models.Dto;
using ApplianceStore.Models.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ApplianceStore.Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppliancesController : ControllerBase
    {
        private readonly IApplianceCrudService _applianceCrudService;
        private IValidator<AddApplianceRequest> _validator;

        public AppliancesController(
            IApplianceCrudService applianceCrudService,
            IValidator<AddApplianceRequest> validator)
        {
            _applianceCrudService = applianceCrudService;
            _validator = validator;
        }

        [HttpDelete]
        public IActionResult DeleteAppliance(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("ID must be a valid Guid.");
            }
            var appliance = _applianceCrudService.GetById(id);
            if (appliance == null)
            {
                return NotFound($"Appliance with ID {id} not found.");
            }
            _applianceCrudService.DeleteAppliance(id);
            return Ok();
        }

        [HttpGet(nameof(GetById))]
        public IActionResult GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("ID must be a valid Guid.");
            }

            var appliance = _applianceCrudService.GetById(id);
            
            if (appliance == null)
            {
                return NotFound($"Appliance with ID {id} not found.");
            }

            return Ok(appliance);
        }

        [HttpGet(nameof(GetAll))]
        public IActionResult GetAll()
        {
            var appliances =  _applianceCrudService.GetAllAppliances();
            return Ok(appliances);
        }

        [HttpPost]
        public IActionResult AddAppliance([FromBody] AddApplianceRequest? applianceRequest)
        {
            if (applianceRequest == null)
                return BadRequest("Appliance data is null.");

            var result = _validator.Validate(applianceRequest);

            if (!result.IsValid)
                return BadRequest(result.Errors);

            var appliance = new Appliance
            {
                Id = Guid.NewGuid(),
                Model = applianceRequest.Model,
                Year = applianceRequest.Year,
                BasePrice = applianceRequest.BasePrice
            };

            _applianceCrudService.AddAppliance(appliance);

            return Ok(appliance);
        }

    }
}
