using ESFE.BusinessLogic.DTOs;
using ESFE.BusinessLogic.UseCases.Brands.Queries.GetBrands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Quotations.Queries.GetQuotations;


public record GetQuotationsQuery : IRequest<List<QuotationResponse>>;


