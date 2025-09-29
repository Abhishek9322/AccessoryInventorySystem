using Application.DTOs;
using Application.Repository.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository.Services
{
    public class AccessoryService:IAccessoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AccessoryService(IUnitOfWork unitOfWork ,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task AddAsync(AccessoryDto dto)
        {
           var accessory=_mapper.Map<Accessory>(dto);
            await _unitOfWork.Accessories.AddAsync(accessory);  
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
           var entity=await _unitOfWork.Accessories.GetByIdAsync(id);
            if (entity != null)
            {
                await _unitOfWork.Accessories.DeleteAsync(id);
                await _unitOfWork.SaveChangesAsync();
            }
            else
            {
                throw new KeyNotFoundException($"Accessroy with ID {id} not found");
            }
        }

        public async Task<IEnumerable<AccessoryDto>> GetAllAsync()
        {
          var accessory=await _unitOfWork.Accessories.GetAllAsync();    
            return _mapper.Map<IEnumerable<AccessoryDto>>(accessory);
        }

        public async Task<AccessoryDto> GetByIdAsync(int id)
        {
            var accessory = await _unitOfWork.Accessories.GetByIdAsync(id);
            return _mapper.Map<AccessoryDto>(accessory);
        }

        public async Task UpdateAsync(AccessoryDto dto)
        {

            // Retrieve the existing accessory to ensure it's tracked by the DbContext
            var accessory = await _unitOfWork.Accessories.GetByIdAsync(dto.Id);
            if(accessory==null)
            {
                throw new KeyNotFoundException($"Accessory with Id{dto.Id} not found..");
            }
            // Update the existing entity's properties with the DTO values
            _mapper.Map(dto, accessory);


            // Mark the entity as modified and save changes
            await _unitOfWork.Accessories.UpdateAsync(accessory);

            var changes = await _unitOfWork.SaveChangesAsync();


            // Verify that changes were saved
            if (changes==0)
            {
                throw new InvalidOperationException("No changes were savesd to the database.");
            }

        }
    }
}
