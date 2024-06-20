using Microsoft.AspNetCore.Mvc;
using WATCHER192.Data;
using WATCHER192.Data.Model;
using WATCHER192.Server.Exceptions;
using WATCHER192.Server.Mappers;
using WATCHER192.Server.Services;
using WATCHER192.Shared.DTOs.NotificationDTOs;


namespace WATCHER192.Server.Controllers
{
    [ApiController]
    [Route("api/notification")]
    public class NotificationController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CientController> _logger;
        private readonly NotificationService _notificationService;

        public NotificationController(IUnitOfWork unitOfWork, ILogger<CientController> logger, NotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _notificationService = notificationService;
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


        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                List<Notification> notifications = await _unitOfWork.NotificationRepository.GetAllByDateDesc();
                if (notifications is null)
                {
                    return NotFound();
                }
                List<DisplayNotificationDTO> noficationDTOs = NotificationMapper.MapNotificationsToDisplayNotificationDTOs(notifications);
                if (noficationDTOs is null)
                {
                    return BadRequest();
                }
                return Ok(noficationDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to get all the notifications \n{errorMessage}", ex.Message);
                return BadRequest();
            }
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] List<CreateNotificationDTO> notificationDto)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            try
            {
                await _notificationService.CreateNotifications(notificationDto);
                return Ok();
            }
            catch (Exception ex) when (ex is ClientNotFoundException || ex is DeviceNotFoundException || ex is NotificationException)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("Impossible to perform the notification task corretly \n{errorStackTrace}", ex.Message);
                return BadRequest();
            }
        }


    }
}
