using FluentValidation;
using Bachend.Models.DTOs;

namespace Bachend.Validation;

public class InstructorCreateDtoValidator : AbstractValidator<InstructorCreateDto>
{
    public InstructorCreateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Bio).MaximumLength(4000);
    }
}

public class CourseCreateDtoValidator : AbstractValidator<CourseCreateDto>
{
    public CourseCreateDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.InstructorId).NotEmpty();
    }
}


