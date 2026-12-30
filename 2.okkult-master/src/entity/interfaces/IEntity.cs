using Okkult.Component;
using Okkult.Event;

namespace Okkult.Entity
{
    public interface IEntity
    {

        public static IEventPublisher EventBus { get; set; }

        public void Tick(BlackBoard blackBoard);
    }
}