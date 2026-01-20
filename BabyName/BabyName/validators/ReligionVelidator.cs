using BabyName.Models;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace BabyName.validators
{
    public class ReligionVelidator : AbstractValidator<Religion>
    {
    }
}
