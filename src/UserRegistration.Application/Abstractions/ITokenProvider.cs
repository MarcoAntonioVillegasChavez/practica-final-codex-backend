using UserRegistration.Domain.Entities;
using UserRegistration.Application.Contracts;

namespace UserRegistration.Application.Abstractions;

public interface ITokenProvider
{
    AccessTokenResult Create(User user);
}
