using FluentValidation;
using PetClinic.Endpoints;

namespace PetClinic.Validation;

public sealed class CreateOwnerRequestValidator : AbstractValidator<CreateOwnerRequest>
{
    public CreateOwnerRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(30);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(255);
        RuleFor(x => x.City).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Telephone).NotEmpty().Matches(@"^\d{10}$");
    }
}

public sealed class UpdateOwnerRequestValidator : AbstractValidator<UpdateOwnerRequest>
{
    public UpdateOwnerRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(30);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(255);
        RuleFor(x => x.City).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Telephone).NotEmpty().Matches(@"^\d{10}$");
    }
}

public sealed class CreatePetRequestValidator : AbstractValidator<CreatePetRequest>
{
    public CreatePetRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(30);
        RuleFor(x => x.BirthDate).Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Birth date must not be in the future.");
        RuleFor(x => x.TypeId).GreaterThan(0);
    }
}

public sealed class UpdatePetRequestValidator : AbstractValidator<UpdatePetRequest>
{
    public UpdatePetRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(30);
        RuleFor(x => x.BirthDate).Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Birth date must not be in the future.");
        RuleFor(x => x.TypeId).GreaterThan(0);
    }
}

public sealed class CreateVisitRequestValidator : AbstractValidator<CreateVisitRequest>
{
    public CreateVisitRequestValidator()
    {
        RuleFor(x => x.Description).NotEmpty().MaximumLength(255);
    }
}
