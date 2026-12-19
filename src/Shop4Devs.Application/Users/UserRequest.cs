using System.Text;
using FluentValidation;

namespace Shop4Devs.Application.Users;

public sealed record UserRequest(string Name, string Email, string Password);

internal sealed class UserRequestValidator : AbstractValidator<UserRequest>
{
    // BCrypt ignores everything after this, so a longer password would be weaker than it looks.
    private const int MaximumPasswordBytes = 72;

    public UserRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().Length(3, 100);
        RuleFor(request => request.Email).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(request => request.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Must(password => password is null || Encoding.UTF8.GetByteCount(password) <= MaximumPasswordBytes)
            .WithMessage("'Password' deve ter no máximo 72 bytes.");
    }
}
