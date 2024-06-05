using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WATCHER192.Data.Repositories;
using WATCHER192.Data;
using WATCHER192.Data.Model;
using WATCHER192.Shared.DTOs.AgentConfiguration;


namespace WATCHER192.Server.Controllers
{
    [ApiController]
    [Route("api/devicefromdatabase")]
    public class DeviceController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CientController> _logger;

        public DeviceController(IUnitOfWork unitOfWork, ILogger<CientController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                Device device = await _unitOfWork.DeviceRepository.Get(id);
                if (device is null)
                {
                    return NotFound();
                }
                return Ok(device);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to get the device from the id '{DeviceId}' \n{ErrorMMessage}", id, ex.Message);
                return BadRequest();
            }
        }

        [HttpGet("GetAllByClientAgentConfig/{clientId}")]
        public async Task<IActionResult> GetAllByClient(int clientId)
        {
            try
            {
                List<Device> devices = await Task.FromResult(_unitOfWork.DeviceRepository.Find(d => d.ClientId == clientId));
                if (devices is null)
                {
                    return NotFound();
                }
                List<AgentInstallDeviceDTO> deviceAgentDtos = new();
                foreach (Device device in devices)
                {
                    AgentInstallDeviceDTO deviceDTO = new()
                    {
                        ClientId = device.ClientId,
                        Id = device.Id,
                        Name = device.Name,
                        DeviceType = device.DeviceType,
                        ServerOrComputer = device.ServerOrComputer,
                        ParentDeviceId = device.ParentDeviceId
                    };
                    deviceAgentDtos.Add(deviceDTO);
                }
                return Ok(deviceAgentDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to get all devices for the clientId '{clientId}' \n{ErrorMMessage}", clientId, ex.Message);
                return BadRequest();
            }
        }

        //[HttpPost("Create")]
        //public async Task<IActionResult> Create([FromBody] Device newDevice)
        //{
        //    try
        //    {
        //        _unitOfWork.DeviceRepository.Add(newDevice);

        //        // Return the list of the client to the agent in order to choose which one it will bind the device
        //        Device device = await _unitOfWork.DeviceRepository.Get();
        //        return Ok(device);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError("Impossible to create the client with the name '{ClientName}' \n{ErrorMMessage}", clientName, ex.Message);
        //        return BadRequest();
        //    }
        //}

    }
}
