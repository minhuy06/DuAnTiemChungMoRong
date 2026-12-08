using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteTCMR.Data.Services.Appointments;
using WebsiteTCMR.Shared.Constants;
using WebsiteTCMR.Shared.DTOs.Appointments;

namespace WebsiteTCMR.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.PhuHuynh)]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    private string GetCurrentMaTk() =>
        User.FindFirstValue(CurrentUserClaims.MaTK) ?? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    [HttpGet]
    public async Task<IActionResult> GetMyAppointments()
    {
        var result = await _appointmentService.GetMyAppointmentsAsync(GetCurrentMaTk());
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("options/vaccines")]
    public async Task<IActionResult> GetVaccines()
    {
        var result = await _appointmentService.GetVaccinesAsync();
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("options/slots")]
    public async Task<IActionResult> GetSlots([FromQuery] DateTime ngayHen)
    {
        var result = await _appointmentService.GetSlotsAsync(ngayHen);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpGet("options/facilities")]
    public async Task<IActionResult> GetFacilities([FromQuery] DateTime ngayHen, [FromQuery] string maKhungGio)
    {
        var result = await _appointmentService.GetFacilitiesAsync(ngayHen, maKhungGio);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto)
    {
        var result = await _appointmentService.CreateAsync(GetCurrentMaTk(), dto);
        if (result.IsSuccess)
            return StatusCode(StatusCodes.Status201Created, result.Response);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPut("{maLichHen}")]
    public async Task<IActionResult> Update(string maLichHen, [FromBody] UpdateAppointmentDto dto)
    {
        var result = await _appointmentService.UpdateAsync(GetCurrentMaTk(), maLichHen, dto);
        return StatusCode(result.StatusCode, result.Response);
    }

    [HttpPut("{maLichHen}/cancel")]
    public async Task<IActionResult> Cancel(string maLichHen, [FromBody] CancelAppointmentDto dto)
    {
        var result = await _appointmentService.CancelAsync(GetCurrentMaTk(), maLichHen, dto);
        return StatusCode(result.StatusCode, result.Response);
    }
}
