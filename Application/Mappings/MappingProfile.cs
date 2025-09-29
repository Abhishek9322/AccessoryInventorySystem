using Application.DTOs;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mappings
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Accessory, AccessoryDto>().ReverseMap();
            CreateMap<AccessoryDto, Accessory>().
                ForMember(s => s.Id, c => c.Ignore());


            //Employee Mappling

            CreateMap<Employee ,EmployeeDto>()
                .ForMember(d=>d.Password, c => c.Ignore());

            CreateMap<EmployeeDto, Employee>()
                //.ForMember(c => c.Id, c => c.Ignore());
                .ForMember(d => d.UserId, c => c.Ignore())
                .ForMember(o => o.PasswordHash, c => c.Ignore());



            //Request Dto
            CreateMap<Request, RequestDto>();
            CreateMap<RequestDto, Request>()
                .ForMember(d => d.Employee, o => o.Ignore())
                .ForMember(d => d.Accessory, o => o.Ignore());
                



            CreateMap<Assignment, AssignmentDto>()
                .ForMember(d => d.EmployeeEmail, c => c.MapFrom(s => s.Employee.Name))
                .ForMember(d => d.EmployeeEmail, o => o.MapFrom(s => s.Employee.Email))
                .ForMember(ss=>ss.AccessoryName ,o=>o.MapFrom(s => s.Accessory.Name)).
                ReverseMap();

            CreateMap<AssignmentDto, Assignment>()
               .ForMember(dest => dest.Employee, opt => opt.Ignore())
               .ForMember(dest => dest.Accessory, opt => opt.Ignore());
        }
    }
}
