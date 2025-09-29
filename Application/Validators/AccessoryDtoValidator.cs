using Application.DTOs;
using Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators
{
    public class AccessoryDtoValidator:AbstractValidator<AccessoryDto>
    {
        public AccessoryDtoValidator()
        {
            RuleFor(x=>x.Name).NotEmpty().MaximumLength(100).WithMessage("Enter Name..");
            RuleFor(x=>x.Quantity).GreaterThanOrEqualTo(0).WithMessage("Enter the quantity..");
            RuleFor(x => x.Condition).Must(c => new[] { "New", "Used", "Damaged" }.Contains(c)).WithMessage("Invalid Condition");
            RuleFor(x => x.PurchaseDate).NotEmpty();
        }

    }
}
