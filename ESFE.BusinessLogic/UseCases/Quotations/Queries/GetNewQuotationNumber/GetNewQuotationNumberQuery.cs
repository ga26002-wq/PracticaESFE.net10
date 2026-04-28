using ESFE.BusinessLogic.UseCases.Brands.Queries.GetBrands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Quotations.Queries.GetNewQuotationNumber;

public record GetNewQuotationNumberQuery : IRequest<long>;

