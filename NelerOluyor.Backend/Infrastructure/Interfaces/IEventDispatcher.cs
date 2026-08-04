using NelerOluyor.Models.Entities;

namespace NelerOluyor.Backend.Infrastructure.Interfaces;

/// <summary>
/// Outbox mesajlarını işleyip ilgili kanalda yayınlayan dispatcher arayüzü.
/// Şu an SignalR implementasyonu kullanılıyor; ileride RabbitMQ/Kafka
/// gibi bir Message Broker eklenecekse bu interface'in yeni bir implementasyonu
/// oluşturulur ve DI'ya kayıt edilir.
/// </summary>
public interface IEventDispatcher
{
    /// <summary>
    /// Bir Outbox mesajını işler. EventType'a göre doğru kanalı seçer.
    /// </summary>
    Task DispatchAsync(OutboxMessage message, CancellationToken cancellationToken = default);
}
