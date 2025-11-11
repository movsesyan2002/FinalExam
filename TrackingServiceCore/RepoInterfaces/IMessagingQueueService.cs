namespace TrackingServiceCore.RepoInterfaces;

public interface IMessageQueueService
{
    void Publish(string queueName, string message);
    void PublishJson<T>(string queueName, T payload);
}