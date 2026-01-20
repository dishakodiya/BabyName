using BabyName.Models;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace BabyName.validators
{
    public class CategorieValidator : AbstractValidator<Category>
    {
        public CategorieValidator()
        {
            RuleFor(c => c.CategoryName)
                .NotEmpty().WithMessage("Category name is required.");
            RuleFor(c => c.UserId).NotEmpty();
        }
    }
}
