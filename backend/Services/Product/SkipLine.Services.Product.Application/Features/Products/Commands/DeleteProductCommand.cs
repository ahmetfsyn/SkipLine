using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace SkipLine.Services.Product.Application.Features.Products.Commands
{
    public record DeleteProductCommand(
        Guid Id
    ) : IRequest;
}