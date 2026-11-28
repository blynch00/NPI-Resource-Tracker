using System;
using BackendApi.Models;
using BackendApi.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace BackendApi.Application.Providers.Queries;

public class GetProviderInfo
{
    public class Query : IRequest<Provider>
    {
        public required string Npi {get;set;}

        public class Handler(AppDbContext context) : IRequestHandler<Query, Provider>
        {
            public async Task<Provider> Handle(Query request, CancellationToken cancellationToken)
            {
                var provider= await context.Providers.FindAsync(request.Npi, cancellationToken);
                if (provider == null) throw new Exception ("Activity Not Found");

                return provider;
            }
        }
    }
}
