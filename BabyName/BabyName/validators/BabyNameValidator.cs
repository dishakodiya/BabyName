using BabyName.Models;
using FluentValidation;
using FluentValidation.AspNetCore;


namespace BabyName.validators
{
    public class BabyNameValidator : AbstractValidator<Models.BabyName>
    {
        public BabyNameValidator() { 

          RuleFor(x => x.Name).NotEmpty();
          RuleFor(x => x.Meaning).NotEmpty();
          RuleFor(x => x.Religion).NotEmpty();
          RuleFor(x => x.CategoryName).NotEmpty();
          RuleFor(x => x.GenderName).NotEmpty();
          RuleFor(x => x.CategoryName).NotEmpty();

        }
    }
}
