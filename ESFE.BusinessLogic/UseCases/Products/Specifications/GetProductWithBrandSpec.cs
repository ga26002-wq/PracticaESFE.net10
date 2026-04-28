using Ardalis.Specification;
using ESFE.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.BusinessLogic.UseCases.Products.Specifications
{
    public class GetProductWithBrandSpec : Specification<Product>
    {
        public GetProductWithBrandSpec()
        {
            Query.Include(P => P.Brand);
        }
}
}