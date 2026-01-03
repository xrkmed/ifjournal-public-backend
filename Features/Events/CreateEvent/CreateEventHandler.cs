using IFJournal.API.Data;
using IFJournal.API.Models;
using MediatR;

namespace IFJournal.API.Features.Events.CreateEvent;

public class CreateEventHandler(AppDbContext context, Infrastructure.Services.IImageService imageService) : IRequestHandler<CreateEventCommand, CreateEventResponse>
{
    public async Task<CreateEventResponse> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        var imageUrl = await imageService.SaveImageAsync(request.ImageBase64, "events");

        var evt = new Event
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Location = request.Location,
            ImageUrl = imageUrl
            // Audit properties filled by interceptor
        };

        context.Events.Add(evt);
        await context.SaveChangesAsync(cancellationToken);

        return new CreateEventResponse(evt.Id);
    }
}
