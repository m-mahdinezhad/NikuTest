using Employee.Application.DTOs;
using Employee.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Employee.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EmployeesController : ControllerBase
{
    private readonly EmployeeService _employeeService;

    public EmployeesController(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    /// <summary>
    /// ایجاد کارمند جدید
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
    {
        try
        {
            var employee = await _employeeService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = employee!.Id }, employee);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// دریافت اطلاعات کارمند
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null) return NotFound("کارمند یافت نشد.");
        return Ok(employee);
    }

    /// <summary>
    /// دریافت لیست کارکنان با صفحه‌بندی و فیلتر
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? department = null, [FromQuery] string? search = null)
    {
        var employees = await _employeeService.GetAllAsync(page, pageSize, department, search);
        var totalCount = await _employeeService.GetCountAsync(department, search);
        return Ok(new { Data = employees, TotalCount = totalCount, Page = page, PageSize = pageSize });
    }

    /// <summary>
    /// ویرایش اطلاعات کارمند
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmployeeDto dto)
    {
        var employee = await _employeeService.UpdateAsync(id, dto);
        if (employee == null) return NotFound("کارمند یافت نشد.");
        return Ok(employee);
    }

    /// <summary>
    /// بروزرسانی Preferences کارمند
    /// </summary>
    [HttpPatch("{id:guid}/preferences")]
    [ProducesResponseType(typeof(EmployeeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePreferences(Guid id, [FromBody] UpdatePreferencesDto dto)
    {
        var employee = await _employeeService.UpdatePreferencesAsync(id, dto);
        if (employee == null) return NotFound("کارمند یافت نشد.");
        return Ok(employee);
    }
}
