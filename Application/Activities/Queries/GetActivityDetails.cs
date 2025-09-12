using System;
using System.Threading;
using System.Threading.Tasks;
using Domain;
using MediatR;
using Persistence;

namespace Application.Activities.Queries
{
    public class GetActivityDetails
    {
        // The Query (request) object
        public class Query : IRequest<Activity>
        {
            public string Id { get; set; }
        }

        // The Handler
        public class Handler(AppDbContextp context) : IRequestHandler<Query, Activity>
        {
          

            public async Task<Activity> Handle(Query request, CancellationToken cancellationToken)
            {
                var activity = await context.Activities.FindAsync([ request.Id ],cancellationToken
                );

                if (activity == null)
                    throw new Exception("Activity not found");

                return activity;
            }
        }
    }
}
