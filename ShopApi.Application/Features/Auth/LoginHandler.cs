using System;
using MediatR;

namespace ShopApi.Application.Features.Auth;

public record LoginCommand(string Email, string Password):IRequest<string>;
public class LoginHandler : IRequestHandler<LoginCommand, string>
{
    
    public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
