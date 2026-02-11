using Microsoft.AspNetCore.Mvc;
using ApplianceStore.DL.Interfaces;
using ApplianceStore.Models.Dto;
using ApplianceStore.Models.Requests;

namespace ApplianceStore.Host.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientRepository _clientRepository;

        public ClientController(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        [HttpPost]
        public IActionResult AddClient([FromBody] AddClientRequest request)
        {
            if (request == null)
                return BadRequest();

            var client = new Client
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Email = request.Email,
                Discount = request.Discount
            };

            _clientRepository.AddClient(client);

            return Ok(client);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var clients = _clientRepository.GetAllClients();
            return Ok(clients);
        }
    }
}
