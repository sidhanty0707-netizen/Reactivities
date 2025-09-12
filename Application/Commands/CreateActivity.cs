using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Persistence;
using Domain;

namespace Application.Activities.Commands
{
    public class CreateActivity
    {
        public class Command : IRequest<string>
        {
            public Activity Activity { get; set; } = null!;
        }

        public class Handler : IRequestHandler<Command, string>
        {
            private readonly AppDbContextp _context;

            public Handler(AppDbContextp context)
            {
                _context = context;
            }

            public async Task<string> Handle(Command request, CancellationToken cancellationToken)
            {
                if (request.Activity == null)
                    throw new ArgumentNullException(nameof(request.Activity), "Activity cannot be null");

                _context.Activities.Add(request.Activity);

                await _context.SaveChangesAsync(cancellationToken);

                return request.Activity.Id; // Assuming Id is a GUID auto-generated
            }
        }
    }
}
