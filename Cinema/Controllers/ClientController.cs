using Cinema.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Cinema.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _clientService;
        private readonly ILogger<ClientsController> _logger;

        public ClientsController(IClientService clientService, ILogger<ClientsController> logger)
        {
            _clientService = clientService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
        {
            try
            {
                var clients = await _clientService.GetAllAsync();
                var clientDtos = clients.Select(c => new ClientDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Surname = c.Surname,
                    Age = c.Age,
                    Phone = c.Phone
                });
                return Ok(clientDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting clients");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDto>> GetClient(Guid id)
        {
            try
            {
                var client = await _clientService.GetByIdAsync(id);
                if (client == null)
                    return NotFound(new { error = "Client not found" });

                var clientDto = new ClientDto
                {
                    Id = client.Id,
                    Name = client.Name,
                    Surname = client.Surname,
                    Age = client.Age,
                    Phone = client.Phone
                };
                return Ok(clientDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting client with id {Id}", id);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<ClientDto>> CreateClient([FromBody] CreateClientDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var (client, error) = await _clientService.CreateClientAsync(
                    createDto.Name,
                    createDto.Surname,
                    createDto.Age,
                    createDto.Phone);

                if (!string.IsNullOrEmpty(error))
                    return BadRequest(new { error });

                var clientDto = new ClientDto
                {
                    Id = client.Id,
                    Name = client.Name,
                    Surname = client.Surname,
                    Age = client.Age,
                    Phone = client.Phone
                };

                return CreatedAtAction(nameof(GetClient), new { id = clientDto.Id }, clientDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating client");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ClientDto>> UpdateClient(Guid id, [FromBody] UpdateClientDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var (client, error) = await _clientService.UpdateClientAsync(
                    id, updateDto.Name, updateDto.Surname, updateDto.Age, updateDto.Phone);

                if (!string.IsNullOrEmpty(error))
                    return BadRequest(new { error });

                if (client == null)
                    return NotFound(new { error = "Client not found" });

                var clientDto = new ClientDto
                {
                    Id = client.Id,
                    Name = client.Name,
                    Surname = client.Surname,
                    Age = client.Age,
                    Phone = client.Phone
                };

                return Ok(clientDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating client with id {Id}", id);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(Guid id)
        {
            try
            {
                var deleted = await _clientService.DeleteAsync(id);
                if (!deleted)
                    return NotFound(new { error = "Client not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting client with id {Id}", id);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }
    }
}
