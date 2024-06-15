using Microsoft.AspNetCore.Mvc;
using WATCHER192.Data;
using WATCHER192.Data.Model;
using WATCHER192.Shared.DTOs.AgentConfiguration;
using WATCHER192.Shared.Notifications;

namespace WATCHER192.Server.Controllers
{
    [ApiController]
    [Route("api/notification")]
    public class NotificationController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CientController> _logger;

        public NotificationController(IUnitOfWork unitOfWork, ILogger<CientController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }


        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                Notification notification = await _unitOfWork.NotificationRepository.Get(id);
                if (notification is null)
                {
                    return NotFound();
                }
                return Ok(notification);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to get the notification from the id '{notifId}' \n{errorMessage}", id, ex.Message);
                return BadRequest();
            }
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] NotificationDto notificationDto)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            try
            {
                string clientName = _unitOfWork.ClientRepository.FindBy(c => c.Devices.Any(d => d.Id == notificationDto.DeviceId)).Name;
                if (clientName is null)
                    return BadRequest();

                //Notification notification = new()



                //// Create the device in the database
                //Device device = new(newDevice.Name, newDevice.DeviceType, newDevice.ClientId)
                //{
                //    Brand = newDevice.Brand,
                //    Model = newDevice.Model,
                //    OperatingSystem = newDevice.OperatingSystem,
                //    Distribution = newDevice.Distribution,
                //    ServerOrComputer = newDevice.ServerOrComputer,
                //    ParentDeviceId = newDevice.ParentDeviceId,
                //};
                //_unitOfWork.DeviceRepository.Add(device);
                //int isAdded = await _unitOfWork.Complete();
                //if (isAdded == 0)
                //{
                //    return BadRequest();
                //}

                //// Return the DataTransferObject 
                //AgentInstallDeviceDTO deviceCreated = new()
                //{
                //    Id = device.Id,
                //    Name = device.Name,
                //    DeviceType = device.DeviceType,
                //    Brand = device.Brand,
                //    Model = device.Model,
                //    OperatingSystem = device.OperatingSystem,
                //    Distribution = device.Distribution,
                //    ServerOrComputer = device.ServerOrComputer,
                //    ParentDeviceId = device.ParentDeviceId,
                //    ClientId = device.ClientId
                //};

                return Ok(clientName);
            }
            catch (Exception ex)
            {
                //_logger.LogError("Impossible to create the device with the name '{ClientName}' \n{errorMessage}", newDevice.Name, ex.Message);
                return BadRequest();
            }
        }


    }
}
