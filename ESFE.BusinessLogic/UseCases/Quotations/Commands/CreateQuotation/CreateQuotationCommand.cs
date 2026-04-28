using ESFE.BusinessLogic.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Quotations.Commands.CreateQuotation;


public record CreateQuotationCommand(CreateQuotationRequest Request) : IRequest<long>;