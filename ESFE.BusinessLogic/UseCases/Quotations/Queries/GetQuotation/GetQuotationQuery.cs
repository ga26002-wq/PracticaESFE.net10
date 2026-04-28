using ESFE.BusinessLogic.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Quotations.Queries.GetQuotation;

public record GetQuotationQuery(long quotationId) : IRequest<QuotationResponse>;

