using System.Collections;
using System.Collections.Generic;
using Event;
using Godot;

namespace Service
{
    // service for handling currency transacations in TEFG
    public partial class CurrencyService: Resource, IEventPublisher
    {
        [Export]
        public int Balance {get; set;} // the player's current balance
        public Dictionary<int, ArrayList> Subscriptions { get; set; }

        // add to players currency balance
        public void Add(int amount)
        {
            this.Balance += amount;
        }

        public void Publish()
        {
            
        }

        public void Subscribe(IEventSubscriber subscriber)
        {
            throw new System.NotImplementedException();
        }
    }   
}