using FastEndpoints;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ServidorJusteat.Contracts;
using ServidorJusteat.Entities;
using ServidorJusteat.Infrastructure.Persistence;

namespace ServidorJusteat.Endpoints.Users;

internal sealed record RegisterUserBody(User User);

internal sealed class RegisterUser : Endpoint<RegisterUserBody, MessageResponse>
{
    private readonly AppDbContext _db;

    public RegisterUser(AppDbContext db) => _db = db;

    public override void Configure()
    {
        Post("/User_Register");
        AllowAnonymous();
        Validator<RegisterUserValidator>();
    }

    public override async Task HandleAsync(RegisterUserBody req, CancellationToken ct)
    {
        var exists = await _db.Users.AnyAsync(u => u.Username == req.User.Username, ct);
        if (exists)
        {
            await SendAsync(new MessageResponse("This username is taken"), 400, cancellation: ct);
            return;
        }

        if (!string.IsNullOrEmpty(req.User.Password))
            req.User.Password = BCrypt.Net.BCrypt.HashPassword(req.User.Password);

        _db.Users.Add(req.User);
        await _db.SaveChangesAsync(ct);
        await SendAsync(new MessageResponse("User registered"), cancellation: ct);
    }
}

internal sealed class RegisterUserValidator : Validator<RegisterUserBody>
{
    public RegisterUserValidator()
    {
        RuleFor(x => x.User.Username)
            .NotEmpty()
            .NotEqual("hola");

        RuleFor(x => x.User.Email)
            .NotEmpty()
            .EmailAddress()
            .WithMessage("The email must have a valid format and include '@'.");

        RuleFor(x => x.User.Password)
            .NotEmpty()
            .MinimumLength(8)
            .WithMessage("The password must be at least 8 characters long.");
    }
}
