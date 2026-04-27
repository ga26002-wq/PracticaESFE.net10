using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Brands.Commands.DeleteBrand;
public record DeleteBrandCommand(int brandId) : IRequest<int>;
  
