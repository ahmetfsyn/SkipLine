using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SkipLine.Services.Product.WebApi.Endpoints.Requests
{
    public record UpdateProductRequest(
        string Name,
decimal Price,
int Stock
    );
}