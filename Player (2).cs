using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11
{
    internal class Player
    {
        private string name;
        private PlayerInventory inventory;

        public Player(string name, PlayerInventory inventory)
        {
            this.name = name;
            this.inventory = inventory;
        }
  

        public void PickUpItem(Item item)
        {
            inventory.AddItem(item);
        }

        public void ShowInventory()
        {
            Console.WriteLine($"Игрок:{name}");
            inventory.ShowItems();
            Console.WriteLine($"Общий вес инвентаря: {inventory.GetTotalWeight()}");
            Console.WriteLine($"Общая стоимость инвентаря: {inventory.GetTotalPrice()}");
        }

        public int GetInventoryValue()
        { 
            return inventory.GetTotalPrice();
        }
    }
    
}
