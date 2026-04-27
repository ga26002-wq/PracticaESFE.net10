using ESFE.BusinessLogic.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Brands.Queries.GetBrands;

public record GetBrandsQuery() : IRequest<List<BrandResponse>>;
