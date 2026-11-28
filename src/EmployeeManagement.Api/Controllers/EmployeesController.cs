using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Api.Contracts;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/employees")]
public sealed class EmployeesController(
    IEmployeeService employees, IDepartmentService departments, IEmployeeResponseMapper responseMapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PageResponse<EmployeeResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PageResponse<EmployeeResponse>>> GetEmployees(
        [FromQuery] string? search, [FromQuery] Guid? departmentId,
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await employees.GetEmployeesPageAsync(search, departmentId, page, pageSize, cancellationToken);
        return Ok(new PageResponse<EmployeeResponse>(result.Items.Select(responseMapper.Map).ToList(),
            page, pageSize, result.TotalCount, (int)Math.Ceiling(result.TotalCount / (double)pageSize)));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeResponse>> GetEmployee(Guid id, CancellationToken cancellationToken)
    {
        var employee = await employees.GetEmployeeByIdAsync(id, cancellationToken);
        return employee is null
            ? EmployeeNotFound(id)
            : Ok(responseMapper.Map(employee));
    }

    [HttpPost]
    [Authorize(Policy = "Administrator")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmployeeResponse>> CreateEmployee(
        EmployeeWriteRequest request, CancellationToken cancellationToken)
    {
        if (request.DepartmentId == Guid.Empty || !await departments.DepartmentExistsAsync(request.DepartmentId, cancellationToken))
            ModelState.AddModelError(nameof(request.DepartmentId), "Select an existing department.");
        if (!Enum.IsDefined(request.Role)) ModelState.AddModelError(nameof(request.Role), "Select a supported employee role.");
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var employee = await employees.AddEmployeeAsync(request.ToDomain(), cancellationToken);
        var response = responseMapper.Map(employee);
        return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateEmployee(Guid id, EmployeeWriteRequest request, CancellationToken cancellationToken)
    {
        var existing = await employees.GetEmployeeByIdAsync(id, cancellationToken);
        if (existing is null) return EmployeeNotFound(id);
        if (request.DepartmentId == Guid.Empty || !await departments.DepartmentExistsAsync(request.DepartmentId, cancellationToken))
            ModelState.AddModelError(nameof(request.DepartmentId), "Select an existing department.");
        if (!Enum.IsDefined(request.Role)) ModelState.AddModelError(nameof(request.Role), "Select a supported employee role.");
        else if (request.Role != existing.Role)
            ModelState.AddModelError(nameof(request.Role), "Changing an employee's role is not supported by this update operation.");
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        await employees.UpdateEmployeeAsync(id, request.FirstName, request.LastName, request.Email,
            request.DepartmentId, new(request.BaseSalary, request.Currency.Trim().ToUpperInvariant()), request.ToAddress(), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEmployee(Guid id, CancellationToken cancellationToken)
    {
        if (!await employees.DeleteEmployeeAsync(id, cancellationToken)) return EmployeeNotFound(id);
        return NoContent();
    }

    [HttpGet("management-summary")]
    [Authorize(Policy = "Administrator")]
    public async Task<IActionResult> GetManagementSummary(CancellationToken cancellationToken) =>
        Ok(new { employeeCount = (await employees.GetEmployeesAsync(cancellationToken)).Count });

    private ObjectResult EmployeeNotFound(Guid id) =>
        Problem(statusCode: StatusCodes.Status404NotFound, title: "Employee not found",
            detail: $"Employee '{id}' was not found.");
}
