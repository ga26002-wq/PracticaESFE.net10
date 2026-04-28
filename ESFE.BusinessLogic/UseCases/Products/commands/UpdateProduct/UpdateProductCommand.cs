using ESFE.BusinessLogic.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Products.commands.UpdateProduct
{
    public record UpdateProductCommand(UpdateProductRequest Request) : IRequest<long>;
}
