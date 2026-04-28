using ESFE.BusinessLogic.DTOs;
using ESFE.DataAccess.interfaces;
using ESFE.Entities;
using MediatR;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Users.Queries.GetUser;

internal sealed class GetUserHandler(IEfRepository<User> _repository)
        : IRequestHandler<GetUserQuery, UserByIdResponse>
{
    public async Task<UserByIdResponse> Handle(GetUserQuery query, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(query.userId, cancellationToken);

        if (user is null)
        {
            return new UserByIdResponse();
        }

        return user.Adapt<UserByIdResponse>();
    }
}


