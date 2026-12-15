using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.Model;
using Microsoft.AspNetCore.Http;
using WebAPI.Model.Entities;
using WebAPI.Model.DTO;
using WebAPI.Model.Enums;
using WebAPI.Service.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
namespace WebAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
       
private readonly IEmployeeService _employeeService;
        private readonly IMapper mapper;

        public EmployeesController(IEmployeeService employeeService, IMapper mapper)
    {
        _employeeService = employeeService;
            this.mapper = mapper;
        }
       
  
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound(new BaseResponseModel
                {
                    Status = false,
                    Message = "Employee not found"
                });
            }

            return Ok(new BaseResponseModel
            {
                Status = true,
                Message = "Employee fetched successfully",
                Data = employee
            });
        }

        #region EmployeeId
        [HttpGet("next-id")]
        public async Task<IActionResult> GetNextEmployeeId()
        {
            var id = await _employeeService.GetNextEmployeeId();

            return Ok(new
            {
                employeeId = id
            });
        }
        #endregion
        //add employee with file upload
        [HttpPost("AddEmployee")]
        public async Task<IActionResult> Post([FromForm] EmployeeAddDTO employeeAddDTO)
        {
            if (employeeAddDTO == null)
                return BadRequest("Model is null");

         

            // ✅ SAFE ENUM PARSING
            if (!Enum.IsDefined(typeof(Gender), employeeAddDTO.Gender))
                return BadRequest("Invalid Gender");

            if (!Enum.IsDefined(typeof(MaritalStatus), employeeAddDTO.MaritalStatus))
                return BadRequest("Invalid MaritalStatus");

            //map dto to entity
           var employee= mapper.Map<Employee>(employeeAddDTO);
            //var employee = new Employee
            //{
            //    EmpId = employeeAddDTO.EmpId,
            //    Name = employeeAddDTO.Name,
            //    Email = employeeAddDTO.Email,
            //    Phone = employeeAddDTO.Phone,
            //    Designation = employeeAddDTO.Designation,
            //    Department = employeeAddDTO.Department,

            //    Salary = employeeAddDTO.Salary ?? 0,
            //    Allowance = employeeAddDTO.Allowance ?? 0,

            //    IsActive = employeeAddDTO.IsActive,

            //    DOB = employeeAddDTO.DOB ?? DateTime.Now,
            //    JoinDate = employeeAddDTO.JoinDate ?? DateTime.Now,

            //    Gender = employeeAddDTO.Gender,
            //    MaritalStatus = employeeAddDTO.MaritalStatus,

            //    Nationality = employeeAddDTO.Nationality,
            //    Address = employeeAddDTO.Address
            //};

            // ✅ FILE SAVE validation and save
            if (employeeAddDTO.profilePhotoFile != null && employeeAddDTO.profilePhotoFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var extension = Path.GetExtension(employeeAddDTO.profilePhotoFile.FileName);

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

                if (!allowedExtensions.Contains(extension.ToLower()))
                {
                    return BadRequest("Only JPG, JPEG, PNG allowed");
                }

                var fileName = Guid.NewGuid() + extension;

                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await employeeAddDTO.profilePhotoFile.CopyToAsync(stream);
                }

                employee.profilePhotoFile = fileName;
            }

            var created = await _employeeService.CreateEmployeeAsync(employee);



            return Ok(new BaseResponseModel
            {
                Status = true,
                Message = "Employee created successfully",
                Data = created
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();

           
            return Ok(new BaseResponseModel
            {
                Status = true,
                Message = "Employees fetched successfully",
                Data = employees
            });
        }


        [HttpPut("{id}")]
      
        public async Task<IActionResult> UpdateEmployee(int id,[ FromBody]EmployeeUpdateDTO employeeUpdateDTO)
        {

            var employee = mapper.Map<Employee>(employeeUpdateDTO);
            var updated = await _employeeService.UpdateEmployeeAsync(id, employee);

            if (updated == null)
            {
                return NotFound(new BaseResponseModel
                {
                    Status = false,
                    Message = "Employee not found"
                });
            }

            return Ok(new BaseResponseModel
            {
                Status = true,
                Message = "Employee updated successfully",
                Data = updated
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var deleted = await _employeeService.DeleteEmployeeAsync(id);

            if (!deleted)
            {
                return NotFound(new BaseResponseModel
                {
                    Status = false,
                    Message = "Employee not found"
                });
            }

            return Ok(new BaseResponseModel
            {
                Status = true,
                Message = "Employee deleted successfully"
            });
        }



    }
}