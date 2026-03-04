using MediatR;
namespace CompraProgramada.Application.Notifications;

public record RebalanceamentoPorMudancaCestaNotification(long NovaCestaId) : INotification;
public record RebalanceamentoPorDesvioNotification(long ClienteId) : INotification;