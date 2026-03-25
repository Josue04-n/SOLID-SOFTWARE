using CleanTeeth.Domain.Entities;

namespace SOLIDPrinciples.Infrastructure.Notifications.Messaging;

public class WhatsAppMessagingService : IMessagingService
{
    public void Send(Patient patient)
    {
        // Logica de envio...
        Console.WriteLine($"WhatsApp enviado para: {patient.Name}");
    }
}
