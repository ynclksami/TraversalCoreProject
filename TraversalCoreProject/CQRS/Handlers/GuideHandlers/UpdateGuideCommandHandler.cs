using DataAccessLayer.Concrete;
using EntityLayer.Concrete;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TraversalCoreProject.CQRS.Commands.GuideCommands;

namespace TraversalCoreProject.CQRS.Handlers.GuideHandlers
{
    public class UpdateGuideCommandHandler : IRequestHandler<UpdateGuideCommand>
    {
        private readonly Context _context;

        public UpdateGuideCommandHandler(Context context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdateGuideCommand request, CancellationToken cancellationToken)
        {
           var guideid=_context.Guides.Find(request.GuideID);
            guideid.Name= request.Name;
            guideid.Description= request.Description;
            guideid.Image= request.Image;
            guideid.Status = true;
            await _context.SaveChangesAsync();
            return Unit.Value;
        }
    }
}
