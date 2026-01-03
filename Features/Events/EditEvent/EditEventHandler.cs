using IFJournal.API.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IFJournal.API.Features.Events.EditEvent;

public class EditEventHandler(AppDbContext context, Infrastructure.Services.IImageService imageService) : IRequestHandler<EditEventCommand, EditEventResponse>
{
    public async Task<EditEventResponse> Handle(EditEventCommand request, CancellationToken cancellationToken)
    {
        var evt = await context.Events.FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (evt == null)
            throw new KeyNotFoundException($"Evento com ID {request.Id} não encontrado.");

        evt.Title = request.Title;
        evt.Description = request.Description;
        evt.Location = request.Location;
        evt.StartTime = request.StartTime;
        evt.EndTime = request.EndTime;

        if (!string.IsNullOrEmpty(request.ImageBase64))
        {
            var imageUrl = await imageService.SaveImageAsync(request.ImageBase64, "events");
            if (imageUrl != null)
            {
               evt.ImageUrl = imageUrl;
            }
        }

        context.Events.Update(evt);
        await context.SaveChangesAsync(cancellationToken);

        return new EditEventResponse(evt.Id);
    }
}
