using Application.DTOs;
using Application.Repository.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace Application.Repository.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly UserManager<IdentityUser> _userManager;
        public EmployeeService(IUnitOfWork unitOfWork,IMapper mapper, UserManager<IdentityUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
        {
            var employees = await _unitOfWork.Employee.GetAllAsync();
            return _mapper.Map<IEnumerable<EmployeeDto>>(employees);
        }

        public async Task<EmployeeDto> GetByIdAsync(int id)
        {
            var employees = await _unitOfWork.Employee.GetByIdAsync(id);
            return _mapper.Map<EmployeeDto>(employees);
        }

        public async Task<EmployeeDto> GetByEmailAsync(string email)
        {
            var employees = await _unitOfWork.Employee.GetByEmailAsync(email);
            return _mapper.Map<EmployeeDto>(employees);
        }


        //Create the Employee 
        public async Task AddAsync(EmployeeDto dto )
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

             if (string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("Password is required.", nameof(dto.Password));

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email is required.", nameof(dto.Name));

             if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Name is required.", nameof(dto.Name));

            if (!new[] { "Admin", "HR", "IT", "Employee" }.Contains(dto.Role))
                throw new ArgumentException($"Invalid role.:{dto.Role}  .Must be 'Admin','HR','IT','Employee'.", nameof(dto.Role));

            //Check if email already exists in Employee table 
            var existingEmployee = await _unitOfWork.Employee.GetByEmailAsync(dto.Email);
            if (existingEmployee != null)
                throw new InvalidOperationException($"An Employee with Email {dto.Email} already exists.");

            //create Identityuer

            var user = new IdentityUser
            {
                UserName = dto.Email,
                Email = dto.Email
            };

            var reslut = await _userManager.CreateAsync(user, dto.Password);
            if (!reslut.Succeeded)
                throw new InvalidOperationException($"Failed to create user :{string.Join(",",
                    reslut.Errors.Select(e => e.Description))}");


            //Assign role
            var roleResult = await _userManager.AddToRoleAsync(user, dto.Role);
            if(!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                throw new InvalidOperationException($"Failed to  assign role:{string.Join(",",roleResult.Errors.Select(e=>e.Description))}");
            }


            //Create Employee enity
            var employee = _mapper.Map<Employee>(dto);
            employee.UserId=user.Id;
            employee.PasswordHash=_userManager.PasswordHasher.HashPassword(user,dto.Password);

            try
            {
                await _unitOfWork.Employee.AddAsync(employee);
                await _unitOfWork.SaveChangesAsync();
                dto.Id = employee.Id;
            }
            catch(DbUpdateException ex)
            {
                await _userManager.DeleteAsync(user);
                throw new InvalidOperationException($"Failed to save employee to database:{ex.InnerException?.Message ?? ex.Message}");
            }
            

        }


        //Update the Employee 
        public async Task UpdateAsync( int id, EmployeeDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email is required.", nameof(dto.Email));

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Name is required.", nameof(dto.Name));

            if (string.IsNullOrWhiteSpace(dto.Department))
                throw new ArgumentException("Department is required.", nameof(dto.Department));

            if (!new[] { "Admin", "HR", "IT", "Employee" }.Contains(dto.Role))
                throw new ArgumentException($"Invalid role: {dto.Role}. Must be 'Admin', 'HR', 'IT', or 'Employee'.", nameof(dto.Role));


            //Finding Existing Employee
            var employee=await _unitOfWork.Employee.GetByIdAsync(id);
            if (employee == null)
                throw new InvalidOperationException($"Employee with ID {id} not found.");

            //Check for the email  conflicts
            var existingEmployee = await _unitOfWork.Employee.GetByEmailAsync(dto.Email);
            if (existingEmployee != null && existingEmployee.Id != id)
                throw new InvalidOperationException($"An Employee with email {dto.Email} already exists.");

            //Find Identity
            var user = await _userManager.FindByIdAsync(employee.UserId);
            if (user == null)
                throw new InvalidOperationException($"User with ID {employee.UserId} not found");


            //Update Identity 
            user.UserName = dto.Email;
            user.Email=dto.Email;
            var updateResult = await _userManager.UpdateAsync(user);
            if(!updateResult.Succeeded)
                throw new InvalidOperationException($"Failed to update user :{string.Join(",",updateResult.Errors.Select(s=>s.Description))}");


            //Update password if pprovided

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await _userManager.ResetPasswordAsync(user, token, dto.Password);
                if (!passwordResult.Succeeded)
                {
                    throw new InvalidOperationException($"Failed to update password :{string.Join(",", passwordResult.Errors.Select(r => r.Description))}");
                }
            }


            //update role

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (!currentRoles.Contains(dto.Role))
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                if (!removeResult.Succeeded)
                    throw new InvalidOperationException($"Failed to remove roles: {string.Join(", ", removeResult.Errors.Select(e => e.Description))}");
                var addRoleResult = await _userManager.AddToRoleAsync(user, dto.Role);
                if (!addRoleResult.Succeeded)
                    throw new InvalidOperationException($"Failed to assign role: {string.Join(", ", addRoleResult.Errors.Select(e => e.Description))}");
            }




            //Update Employee entity

            _mapper.Map(dto, employee);
            try
            {
                await _unitOfWork.Employee.UpdateAsync(employee);
                await _unitOfWork.SaveChangesAsync();
            }
            catch(InvalidOperationException ex)
            {
                throw new InvalidOperationException($"Failed to update employee :{ex.Message}", ex);
            }



        }
        public async Task DeleteAsync(int id)
        {
            var employee = await _unitOfWork.Employee.GetByIdAsync(id);
            if(employee == null)
                throw new KeyNotFoundException($"Employee with ID {id} not found.");


            // Check for active assignments or pending requests
            ///

            //Requset remaning



            await _unitOfWork.Employee.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
               


        }

      
    }
}
