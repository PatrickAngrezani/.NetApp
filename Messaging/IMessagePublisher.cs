using TesteApp.Entities;

namespace TesteApp.Messaging
{
    public interface IMessagePublisher
    {
        void PublishProductCreated(Product p);
    }
}
