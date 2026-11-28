using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/departments")]
public sealed class DepartmentsController(IDepartmentService departments) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Department>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Department>>> GetDepartments(CancellationToken cancellationToken) =>
        Ok(await departments.GetDepartmentsAsync(cancellationToken));
}
