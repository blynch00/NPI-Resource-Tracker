using System;
using BackendApi.Models;
using BackendApi.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Application.Providers.Queries;

public class GetProviderList
{
    public class Query : IRequest<List<Provider>> {}

    public class Handler(AppDbContext context) : IRequestHandler<Query, List<Provider>>
    {
        public async Task<List<Provider>> Handle(Query request, CancellationToken cancellationToken)
        {
            return await context.Providers.ToListAsync(cancellationToken);
        }
    }
}
