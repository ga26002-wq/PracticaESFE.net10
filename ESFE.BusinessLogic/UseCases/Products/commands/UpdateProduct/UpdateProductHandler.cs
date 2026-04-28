using ESFE.DataAccess.interfaces;
using ESFE.DataAccess.Repositories;
using ESFE.Entities;
using MediatR;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ESFE.BusinessLogic.UseCases.Products.commands.UpdateProduct
{
    internal sealed class UpdateProductHandler(IEfRepository<Product> _repository) : IRequestHandler<UpdateProductCommand, long>
    {
        public async Task<long> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
        {
            try
{
           var existingProduct = await _repository.GetByIdAsync(command.Request.ProductId, cancellationToken);
            if (existingProduct is null) return 0;

            existingProduct = command.Request.Adapt(existingProduct);
             await _repository.UpdateAsync(existingProduct, cancellationToken);

              return existingProduct.ProductId;
}
            catch (Exception)
{
              return 0;
               throw;
}
        }
    }
}


