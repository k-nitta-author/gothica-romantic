using Okkult.Entity;
using Godot;
using System;
namespace Okkult.Event
{
    public class InventoryAdapter : IEvent
    {

        public InventoryResource InventoryResource;

        public string Name { get; set; }

        public InventoryAdapter(InventoryResource inventoryResource)
        {

            InventoryResource = inventoryResource;

        }
    }
}
