using ESFE.BusinessLogic.DTOs;
using ESFE.DataAccess.interfaces;
using ESFE.Entities;
using Mapster;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Quotations.Queries.GetQuotation;

internal sealed class GetQuotationHandler(IEfRepository<Quotation> _repository)
     : IRequestHandler<GetQuotationQuery, QuotationResponse>
{
    public async Task<QuotationResponse> Handle(GetQuotationQuery query, CancellationToken cancellationToken)
    {
        var quotation = await _repository.GetByIdAsync(query.quotationId, cancellationToken);

        if (quotation is null)
        {
            return new QuotationResponse();
        }

        return quotation.Adapt<QuotationResponse>();
    }
}


