using HRLeaves.DTOs;
using HRLeaves.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRLeaves.API.Controllers;

// ── Leave Types Controller ────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LeaveTypesController(ILeaveTypeService service) : ControllerBase
{
    /// <summary>Get all active leave types</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<LeaveTypeDto>>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var data = await service.GetAllAsync();
        return Ok(new ApiResponse<IEnumerable<LeaveTypeDto>>(true, null, data));
    }

    /// <summary>Get leave type by ID</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<LeaveTypeDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await service.GetByIdAsync(id);
        if (data is null) return NotFound(new ApiResponse<object>(false, "Leave type not found.", null));
        return Ok(new ApiResponse<LeaveTypeDto>(true, null, data));
    }

    /// <summary>Create a new leave type</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<LeaveTypeDto>), 201)]
    public async Task<IActionResult> Create([FromBody] CreateLeaveTypeDto dto)
    {
        var data = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.Id }, new ApiResponse<LeaveTypeDto>(true, "Leave type created.", data));
    }

    /// <summary>Update a leave type</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<LeaveTypeDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLeaveTypeDto dto)
    {
        var data = await service.UpdateAsync(id, dto);
        if (data is null) return NotFound(new ApiResponse<object>(false, "Leave type not found.", null));
        return Ok(new ApiResponse<LeaveTypeDto>(true, "Leave type updated.", data));
    }

    /// <summary>Soft-delete a leave type</summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await service.DeleteAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }
}

// ── Employees Controller ──────────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EmployeesController(IEmployeeService service) : ControllerBase
{
    /// <summary>Get all employees</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(new ApiResponse<IEnumerable<EmployeeDto>>(true, null, await service.GetAllAsync()));

    /// <summary>Get employee by ID</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await service.GetByIdAsync(id);
        if (data is null) return NotFound(new ApiResponse<object>(false, "Employee not found.", null));
        return Ok(new ApiResponse<EmployeeDto>(true, null, data));
    }

    /// <summary>Get employee dashboard summary (balances + recent requests)</summary>
    [HttpGet("{id}/dashboard")]
    [ProducesResponseType(typeof(ApiResponse<DashboardSummaryDto>), 200)]
    public async Task<IActionResult> GetDashboard(int id)
    {
        var data = await service.GetDashboardAsync(id);
        if (data is null) return NotFound(new ApiResponse<object>(false, "Employee not found.", null));
        return Ok(new ApiResponse<DashboardSummaryDto>(true, null, data));
    }

    /// <summary>Create a new employee and initialise leave balances</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
    {
        var data = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = data.Id }, new ApiResponse<EmployeeDto>(true, "Employee created.", data));
    }
}

// ── Leave Requests Controller ─────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LeaveRequestsController(ILeaveRequestService service) : ControllerBase
{
    /// <summary>Get all leave requests (filterable + sortable)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] LeaveRequestFilterDto filter) =>
        Ok(new ApiResponse<IEnumerable<LeaveRequestDto>>(true, null, await service.GetAllAsync(filter)));

    /// <summary>Get leave request by ID</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await service.GetByIdAsync(id);
        if (data is null) return NotFound(new ApiResponse<object>(false, "Request not found.", null));
        return Ok(new ApiResponse<LeaveRequestDto>(true, null, data));
    }

    /// <summary>Submit a new leave request</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<LeaveRequestDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> Create([FromBody] CreateLeaveRequestDto dto)
    {
        var (request, error) = await service.CreateAsync(dto);
        if (error is not null) return BadRequest(new ApiResponse<object>(false, error, null));
        return CreatedAtAction(nameof(GetById), new { id = request!.Id },
            new ApiResponse<LeaveRequestDto>(true, "Leave request submitted successfully.", request));
    }

    /// <summary>Approve or reject a leave request</summary>
    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(ApiResponse<LeaveRequestDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> ApproveReject(int id, [FromBody] ApproveRejectDto dto)
    {
        var (request, error) = await service.ApproveRejectAsync(id, dto);
        if (error is not null) return BadRequest(new ApiResponse<object>(false, error, null));
        return Ok(new ApiResponse<LeaveRequestDto>(true,
            dto.Approve ? "Request approved." : "Request rejected.", request));
    }

    /// <summary>Bulk approve or reject multiple leave requests</summary>
    [HttpPatch("bulk-status")]
    public async Task<IActionResult> BulkApproveReject([FromBody] BulkApproveRejectDto dto)
    {
        var (results, error) = await service.BulkApproveRejectAsync(dto);
        if (error is not null) return BadRequest(new ApiResponse<object>(false, error, null));
        return Ok(new ApiResponse<List<LeaveRequestDto>>(true, $"{results.Count} requests processed.", results));
    }

    /// <summary>Cancel a leave request</summary>
    [HttpPatch("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var ok = await service.CancelAsync(id);
        if (!ok) return BadRequest(new ApiResponse<object>(false, "Cannot cancel this request.", null));
        return Ok(new ApiResponse<object>(true, "Request cancelled.", null));
    }

    /// <summary>Export leave requests to CSV</summary>
    [HttpGet("export")]
    [Produces("text/csv")]
    public async Task<IActionResult> ExportCsv([FromQuery] LeaveRequestFilterDto filter)
    {
        var csv = await service.ExportToCsvAsync(filter);
        return File(csv, "text/csv", $"leave-requests-{DateTime.UtcNow:yyyyMMdd}.csv");
    }
}

// ── Leave Balances Controller ─────────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LeaveBalancesController(ILeaveBalanceService service) : ControllerBase
{
    /// <summary>Get all leave balances (optionally filtered by year)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? year) =>
        Ok(new ApiResponse<IEnumerable<LeaveBalanceDto>>(true, null, await service.GetAllAsync(year)));

    /// <summary>Get leave balances for a specific employee</summary>
    [HttpGet("employee/{employeeId}")]
    public async Task<IActionResult> GetByEmployee(int employeeId, [FromQuery] int? year) =>
        Ok(new ApiResponse<IEnumerable<LeaveBalanceDto>>(true, null, await service.GetByEmployeeAsync(employeeId, year)));
}

// ── Leave Settlements Controller ──────────────────────────────────────────────
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LeaveSettlementsController(ILeaveSettlementService service) : ControllerBase
{
    /// <summary>Get all settlement records</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? employeeId) =>
        Ok(new ApiResponse<IEnumerable<LeaveSettlementDto>>(true, null, await service.GetAllAsync(employeeId)));

    /// <summary>Create a manual leave balance adjustment</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<LeaveSettlementDto>), 201)]
    public async Task<IActionResult> Create([FromBody] CreateLeaveSettlementDto dto)
    {
        var data = await service.CreateAsync(dto);
        return Created("", new ApiResponse<LeaveSettlementDto>(true, "Settlement recorded.", data));
    }
}