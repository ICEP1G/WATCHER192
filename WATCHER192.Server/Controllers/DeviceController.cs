using Microsoft.AspNetCore.Mvc;
using WATCHER192.Data;
using WATCHER192.Data.Model;
using WATCHER192.Shared.DTOs.AgentConfiguration;
using WATCHER192.Shared.DTOs.DeviceDTOs;


namespace WATCHER192.Server.Controllers
{
    [ApiController]
    [Route("api/database/device")]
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
                _logger.LogError("Impossible to get the device from the id '{deviceId}' \n{errorMessage}", id, ex.Message);
                return BadRequest();
            }
        }

        [HttpGet("GetAllByClientAgentConfig/{clientId}")]
        public async Task<IActionResult> GetAllByClientAgentConfig(int clientId)
        {
            try
            {
                List<Device> devices = await Task.FromResult(_unitOfWork.DeviceRepository.Find(d => d.ClientId == clientId));
                if (devices is null)
                {
                    return NotFound();
                }
                List<AgentInstallDeviceDTO> deviceAgentDTOs = new();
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
                    deviceAgentDTOs.Add(deviceDTO);
                }
                return Ok(deviceAgentDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to get all devices for the clientId '{clientId}' \n{errorMessage}", clientId, ex.Message);
                return BadRequest();
            }
        }


        [HttpGet("GetAllPhysicalbyClientAgentConfig/{clientId}")]
        public async Task<IActionResult> GetAllPhysicalByClient(int clientId)
        {
            try
            {
                List<Device> devices = await Task.FromResult(_unitOfWork.DeviceRepository.Find(d => d.ClientId == clientId && d.DeviceType.Contains("Physical")));
                if (devices is null)
                {
                    return NotFound();
                }
                List<AgentInstallDeviceDTO> deviceAgentDTOs = new();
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
                    deviceAgentDTOs.Add(deviceDTO);
                }
                return Ok(deviceAgentDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to get all devices for the clientId '{clientId}' \n{errorMessage}", clientId, ex.Message);
                return BadRequest();
            }
        }

        //[HttpGet("GetAllbyClient/{clientId}")]
        //public async Task<IActionResult> GetAllByClient(int clientId)
        //{
        //    try
        //    {
        //        List<Device> devices = await _unitOfWork.DeviceRepository.GetAllWithNestedDevicesByClientId(clientId);

        //        List<DeviceDTO> deviceDTOs = new();
        //        foreach (Device device in devices)
        //        {
        //            DeviceDTO deviceDTO = new()
        //            {
        //                ClientId = device.ClientId,
        //                Id = device.Id,
        //                Name = device.Name,
        //                DeviceType = device.DeviceType,
        //                ServerOrComputer = device.ServerOrComputer,
        //                ParentDeviceId = device.ParentDeviceId
        //            };
        //            deviceAgentDTOs.Add(deviceDTO);
        //        }
        //        return Ok(deviceAgentDTOs);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError("Impossible to get all devices for the clientId '{clientId}' \n{errorMessage}", clientId, ex.Message);
        //        return BadRequest();
        //    }
        //}


        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] AgentInstallDeviceDTO newDevice)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            try
            {
                // Create the device in the database
                Device device = new(newDevice.Name, newDevice.DeviceType, newDevice.ClientId)
                {
                    Brand = newDevice.Brand,
                    Model = newDevice.Model,
                    OperatingSystem = newDevice.OperatingSystem,
                    Distribution = newDevice.Distribution,
                    ServerOrComputer = newDevice.ServerOrComputer,
                    ParentDeviceId = newDevice.ParentDeviceId,
                };
                _unitOfWork.DeviceRepository.Add(device);
                int isAdded = await _unitOfWork.Complete();
                if (isAdded == 0)
                {
                    return BadRequest();
                }

                // Return the DataTransferObject 
                AgentInstallDeviceDTO deviceCreated = new()
                {
                    Id = device.Id,
                    Name = device.Name,
                    DeviceType = device.DeviceType,
                    Brand = device.Brand,
                    Model = device.Model,
                    OperatingSystem = device.OperatingSystem,
                    Distribution = device.Distribution,
                    ServerOrComputer = device.ServerOrComputer,
                    ParentDeviceId = device.ParentDeviceId,
                    ClientId = device.ClientId
                };

                return Ok(deviceCreated);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to create the device with the name '{ClientName}' \n{errorMessage}", newDevice.Name, ex.Message);
                return BadRequest();
            }
        }

    }
}
