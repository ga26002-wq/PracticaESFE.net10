using ESFE.DataAccess.interfaces;
using ESFE.Entities;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Brands.Commands.CreateBrand;

internal sealed class CreateBrandHandler(IEfRepository<Brand> _repository)
    : IRequestHandler<CreateBrandCommand, int>
{
    public async Task<int> Handle(CreateBrandCommand command, CancellationToken cancellationToken)
    {
       try
        {
            var newBrand = command.Request.Adapt<Brand>();

            var createBrand = await _repository.AddAsync(newBrand, cancellationToken);

            return createBrand.BrandId;
        }
        catch (Exception)
        {
            throw;
        }
    }
}

