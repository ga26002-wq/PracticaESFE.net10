using ESFE.DataAccess.Interfaces;
using ESFE.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESFE.BusinessLogic.UseCases.Quotations.Queries.GetNewQuotationNumber;

internal sealed class GetNewQuotationNumberHandler(IEfRepository<Quotation> _repository)
    : IRequestHandler<GetNewQuotationNumberQuery, long>
{
    public async Task<long> Handle(GetNewQuotationNumberQuery query, CancellationToken cancellationToken)
    {
        var quotations = await _repository.ListAsync(cancellationToken);

        var lastQuotationNumber = quotations
             .Select(q => long.TryParse(q.QuotationNumber + "", out long num) ? num : 0L)
             .OrderByDescending(n => n)
             .FirstOrDefault();

        return lastQuotationNumber + 1;
    }
}
