using ESFE.BusinessLogic.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Users.Queries.GetUser;

public record GetUserQuery(int userId) : IRequest<UserByIdResponse>;

