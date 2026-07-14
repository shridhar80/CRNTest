using Application.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators
{
    public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductValidator()
        {
            RuleFor(x => x.ProductName)
                .NotEmpty()
                .WithMessage("Product name is required.")
                .MaximumLength(255)
                .WithMessage("Product name cannot exceed 255 characters.");

            RuleFor(x => x.ModifiedBy)
                .NotEmpty()
                .WithMessage("ModifiedBy is required.")
                .MaximumLength(100)
                .WithMessage("ModifiedBy cannot exceed 100 characters.");
        }
    }
}
