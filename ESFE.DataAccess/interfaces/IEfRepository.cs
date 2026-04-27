using Ardalis.Specification;
using System;
using System.Collections.Generic;
using System.Text;

namespace ESFE.DataAccess.interfaces
{
    public interface IEfRepository<T> : IRepositoryBase<T> where T : class
    {
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();

    }
}
