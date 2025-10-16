/*
 * Copyright © ABB Inc. 2016 -2018
 */

using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using EmployeeAGOne.Application.Interfaces;

namespace EmployeeAGOne.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StandaloneController : ControllerBase
    {
        private readonly IStandaloneService _standaloneService;

        public StandaloneController(IStandaloneService standaloneService)
        {
            _standaloneService = standaloneService;
        }

        [HttpGet("GetDeptCount/{deptId}")]
        public async Task<IActionResult> GetDeptCount(int deptId)
        {
            if (deptId <= 0)
            {
                return BadRequest("Invalid department ID.");
            }

            int count = await _standaloneService.GetDeptCountAsync(deptId);
            return Ok(count);
        }

        [HttpGet("GetTotalSalary/{deptId}")]
        public async Task<IActionResult> GetTotalSalary(int deptId)
        {
            if (deptId <= 0)
            {
                return BadRequest("Invalid department ID.");
            }

            decimal totalSalary = await _standaloneService.GetTotalSalaryAsync(deptId);
            return Ok(totalSalary);
        }

        [HttpGet("GetProjectCount/{deptId}")]
        public async Task<IActionResult> GetProjectCount(int deptId)
        {
            if (deptId <= 0)
            {
                return BadRequest("Invalid department ID.");
            }

            int projectCount = await _standaloneService.GetProjectCountAsync(deptId);
            return Ok(projectCount);
        }

        [HttpPut("UpdateDeptSalary/{deptId}")]
        public async Task<IActionResult> UpdateDeptSalary(int deptId, [FromBody] decimal raisePercentage)
        {
            if (deptId <= 0 || raisePercentage < 0)
            {
                return BadRequest("Invalid input parameters.");
            }

            await _standaloneService.UpdateDeptSalaryAsync(deptId, raisePercentage);
            return NoContent();
        }

        [HttpPost("AssignProject")]
        public async Task<IActionResult> AssignProject([FromBody] int empId, [FromBody] int projectId)
        {
            if (empId <= 0 || projectId <= 0)
            {
                return BadRequest("Invalid employee or project ID.");
            }

            await _standaloneService.AssignProjectAsync(empId, projectId);
            return NoContent();
        }
    }
}
