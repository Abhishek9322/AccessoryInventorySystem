using Application.DTOs;
using Application.Repository.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;   
        public AssignmentService(IUnitOfWork unitOfWork,IMapper mapper) 
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;

        }

        public async Task<IEnumerable<AssignmentDto>> GetAllAsync()
        {
            var assignments = await _unitOfWork.Assignment.GetAllAsync();
            return _mapper.Map<IEnumerable<AssignmentDto>>(assignments);
        }

        public async Task<IEnumerable<AssignmentDto>> GetActiveAssignmentsAsync()
        {
          var assignment=await _unitOfWork.Assignment.GetActiveAssignmentsAsync();
            return _mapper.Map<IEnumerable<AssignmentDto>>(assignment);
        }

      

        public async Task<IEnumerable<AssignmentDto>> GetByAccessoryIdAsync(int accessoryId)
        {
            var accessory = await _unitOfWork.Accessories.GetByIdAsync(accessoryId);
            if (accessory == null)
                throw new KeyNotFoundException($"Accessory with ID {accessoryId} not found..");

            var assignment = await _unitOfWork.Assignment.GetByAccessoryIdAsync(accessoryId);
            return _mapper.Map<IEnumerable<AssignmentDto>>(assignment);
        }

        public async Task<IEnumerable<AssignmentDto>> GetByEmployeeIdAsync(int employeeId)
        {
           var employee=await _unitOfWork.Employee.GetByIdAsync(employeeId);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found");

            var assignment = await _unitOfWork.Assignment.GetByEmployeeIdAsync(employeeId);
            return _mapper.Map<IEnumerable<AssignmentDto>>(assignment);
        }

        public async Task<AssignmentDto> GetByIdAsync(int id)
        {
           var assignment=await _unitOfWork.Assignment.GetByIdAsync(id);
            if(assignment == null)
                throw new KeyNotFoundException($"Assignment with ID {id} not found..");

            return _mapper.Map<AssignmentDto>(assignment);   
        }

        public async Task AddAsync(AssignmentDto dto)
        {
            if (!new[] { "Assigned", "Returned" }.Contains(dto.Status))
                throw new ArgumentException($"Invalid status :{dto.Status}.Must be 'Assignment' or 'Returned'.");

            var employee = await _unitOfWork.Employee.GetByIdAsync(dto.EmployeeId);      //Id matching Employee
            if(employee == null)
                throw new KeyNotFoundException($"Employee with ID {dto.EmployeeId} not found.");

            var accessory = await _unitOfWork.Accessories.GetByIdAsync(dto.AccessoryId);   //accessory id maatchin
            if(accessory == null)
                throw new KeyNotFoundException($"Accessory with ID {dto.AccessoryId} not found.");

            var activeAssignments = await _unitOfWork.Assignment.FindAsync(a =>       //check status assigned or not 
                a.AccessoryId == dto.AccessoryId && a.Status == "Assigned");
            if (activeAssignments.Count() >= accessory.Quantity)
                throw new InvalidOperationException($"Accessory ID {dto.AccessoryId} has no available quantity.");

            var existingAssignment = await _unitOfWork.Assignment.FindAsync(a =>
               a.EmployeeId == dto.EmployeeId &&
               a.AccessoryId == dto.AccessoryId &&
               a.Status == "Assigned");
            if (existingAssignment.Any())
                throw new InvalidOperationException($"Active assignment already exists for Employee ID {dto.EmployeeId} and Accessory ID {dto.AccessoryId}.");

            var assignment = _mapper.Map<Assignment>(dto);
            assignment.IssuedDate = DateTime.UtcNow;
            await _unitOfWork.Assignment.AddAsync(assignment);
            await _unitOfWork.SaveChangesAsync();
            dto.Id = assignment.Id;

        }

      
        public async Task UpdateAsync(AssignmentDto dto)
        {
            if (!new[] { "Assigned", "Returned" }.Contains(dto.Status))
                throw new ArgumentException($"Invalid status: {dto.Status}. Must be 'Assigned' or 'Returned'.");

            var existingAssignment = await _unitOfWork.Assignment.GetByIdAsync(dto.Id);
            if (existingAssignment == null)
                throw new KeyNotFoundException($"Assignment with ID {dto.Id} not found.");

            var employee = await _unitOfWork.Employee.GetByIdAsync(dto.EmployeeId);
            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {dto.EmployeeId} not found.");

            var accessory = await _unitOfWork.Accessories.GetByIdAsync(dto.AccessoryId);
            if (accessory == null)
                throw new KeyNotFoundException($"Accessory with ID {dto.AccessoryId} not found.");

            if (dto.Status == "Assigned")
            {
                var activeAssignments = await _unitOfWork.Assignment.FindAsync(a =>
                    a.AccessoryId == dto.AccessoryId && a.Status == "Assigned" && a.Id != dto.Id);
                if (activeAssignments.Count() >= accessory.Quantity)
                    throw new InvalidOperationException($"Accessory ID {dto.AccessoryId} has no available quantity.");
            }

            _mapper.Map(dto, existingAssignment);
            if (dto.Status == "Returned" && existingAssignment.ReturnDate == null)
                existingAssignment.ReturnDate = DateTime.UtcNow;


            await _unitOfWork.Assignment.UpdateAsync(existingAssignment);     
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task DeleteAsync(int id)
        {
            var assignment = await _unitOfWork.Assignment.GetByIdAsync(id);
            if (assignment == null)
                throw new KeyNotFoundException($"Assignment eith ID{id} not found ...");

            if (assignment.Status == "Assigned")
                throw new InvalidOperationException($"Cannot delete active assignment with ID {id}");

            await _unitOfWork.Assignment.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

    }
}
