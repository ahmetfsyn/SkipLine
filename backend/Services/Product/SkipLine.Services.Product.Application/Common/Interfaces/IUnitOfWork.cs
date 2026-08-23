using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SkipLine.Services.Product.Application.Common.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}