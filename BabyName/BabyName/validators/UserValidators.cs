using BabyName.Models;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace BabyName.validators
{
    public class UserValidators : AbstractValidator<User>
    {
    
        public UserValidators()
        {
            RuleFor(x => x.UserName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6).WithMessage("Password must be at least 6 characters long");
            RuleFor(x => x.Role).NotEmpty().WithMessage("Role is required").Must(role => role == "admin" || role == "user").WithMessage("Role must be either 'admin' or 'user'");
         //RuleFor(x => x.UserName).NotEmpty().WithMessage("Username is required").Matches(@"^[a-zA-Z0-9]+$").WithMessage("Username must be alphanumeric").MustAsync(async (username, cancellation) => !await IsUsernameTakenAsync(username)).WithMessage("Username is already taken");
        }
        //RuleFor(r => r.Email).NotEmpty().WithMessage("email is required").EmailAddress().WithMessage("invalid email format").NotEqual("admin@gmail.com").WithMessage("this email is not allowed");
    }
}
