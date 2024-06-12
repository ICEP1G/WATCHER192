using Microsoft.AspNetCore.Mvc;
using WATCHER192.Data;
using WATCHER192.Data.Model;
using WATCHER192.Data.Repositories;
using WATCHER192.Shared.DTOs.AgentConfiguration;

namespace WATCHER192.Server.Controllers
{
    [ApiController]
    [Route("api/client")]
    public class CientController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CientController> _logger;

        public CientController(IUnitOfWork unitOfWork, ILogger<CientController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }


        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                Client client = await _unitOfWork.ClientRepository.Get(id);
                if (client is null)
                {
                    return NotFound();
                }
                return Ok(client);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to get the client from the id '{clientId}' \n{errorMessage}", id, ex.Message);
                return BadRequest();
            }
        }

        [HttpGet("GetByName/{name}")]
        public IActionResult GetByName(string clientName)
        {
            try
            {
                Client client = _unitOfWork.ClientRepository.FindBy(x => x.Name == clientName);
                if (client is null)
                {
                    return NotFound();
                }

                return Ok(client);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to get the client from the name '{clientName}' provided \n{errorMessage}", clientName, ex.Message);
                return BadRequest();
            }
        }


        [HttpGet("GetByNameFromAgent/{name}")]
        public IActionResult GetByNameFromAgent(string clientName)
        {
            try
            {
                Client client = _unitOfWork.ClientRepository.FindBy(x => x.Name == clientName);
                if (client is null)
                {
                    return NotFound();
                }
                return Ok(client);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to get the client from the name '{clientName}' provided \n{errorMessage}", clientName, ex.Message);
                return BadRequest();
            }
        }


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                List<Client> clients = await _unitOfWork.ClientRepository.GetAll();
                if (clients is null)
                {
                    return NotFound();
                }
                List<AgentInstallClientDTO> clientDTOs = new();
                foreach (Client client in clients)
                {
                    AgentInstallClientDTO clientDTO = new()
                    {
                        Id = client.Id,
                        Name = client.Name
                    };
                    clientDTOs.Add(clientDTO);
                }
                return Ok(clientDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to get all clients from the database \n{errorMessage}", ex.Message);
                return BadRequest();
            }
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] string clientName)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            try
            {
                Client client = new(clientName);
                _unitOfWork.ClientRepository.Add(client);
                await _unitOfWork.Complete();

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to create the client with the name '{clientName}' \n{errorMessage}", clientName, ex.Message);
                return BadRequest();
            }
        }

    }
}
