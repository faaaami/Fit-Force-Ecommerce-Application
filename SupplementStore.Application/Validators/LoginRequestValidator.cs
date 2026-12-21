using FluentValidation;
using SupplementStore.Application.DTOs.Auth;

namespace SupplementStore.Application.Validators;

public class LoginRequestValidator:AbstractValidator<LoginRequest>
{

    public LoginRequestValidator()
    {
        RuleFor(request => request.Password).NotEmpty().WithMessage("Password is required");
        
        RuleFor(request => request.Email).NotEmpty().WithMessage("Email is required");
    }
    
    
    
    
    
}