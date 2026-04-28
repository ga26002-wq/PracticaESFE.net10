using ESFE.DataAccess.interfaces;
using ESFE.Entities;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Users.Commands.CreateUser;

internal sealed class CreateUserHandler(IEfRepository<User> _repository)
    : IRequestHandler<CreateUserCommand, int>
{
    public  async Task<int> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var newUser = command.Request.Adapt<User>();
            var createdUser = await _repository.AddAsync(newUser, cancellationToken);
            return createdUser.UserId;
        }
        catch (Exception)
        {
            return 0;
            throw;
        }
      }
}

