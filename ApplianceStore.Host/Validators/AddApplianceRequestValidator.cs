using ApplianceStore.Models.Requests;
using FluentValidation;
using System;

namespace ApplianceStore.Host.Validators
{
    public class AddApplianceRequestValidator : AbstractValidator<AddApplianceRequest>
    {
        public AddApplianceRequestValidator()
        {
            RuleFor(x => x.Model)
                .NotNull()
                .NotEmpty()
                .MaximumLength(10).WithMessage("Model cannot exceed 10 characters.")
                .MinimumLength(2).WithMessage("Model cannot be below 2 characters.")
                .WithMessage("Model is required.");
        
            RuleFor(x => x.Year)
                .InclusiveBetween(1970, DateTime.Now.Year + 1)
                .WithMessage($"Year must be between 1886 and {DateTime.Now.Year + 1}.");
        }
    }
}
