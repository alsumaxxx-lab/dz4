using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11
{
    internal class PlayerInventory
    {
        private Item[] items;
        private float weightCapacity;
        private int index;

        public PlayerInventory(int size,float weightCapacity)
        { 
            this.weightCapacity = weightCapacity;
            items = new Item[size];
            this.index = 0;
        }

        public void AddItem(Item item)
        {
            if (index >= items.Length)
            {
                Console.WriteLine("Инвентарь полон");
                return;
            }
            if (GetTotalWeight() +  item.Weight > weightCapacity)
            {
                Console.WriteLine("Инвентарь не может вместить этот предмет");
                return;
            }
            items[index] = item;
            index++;
            Console.WriteLine($"{item.Name} добавлен в инвентарь");
        }

        public float GetTotalWeight()
        {
            float totalWeight = 0;
            for (int i = 0; i < index; i++)
            {
                totalWeight += items[i].Weight;
            }
            return totalWeight;
        }

        public int GetTotalPrice()
        {
            int totalPrice = 0;
            for (int i = 0;i < index;i++)
            {
                totalPrice += items[i].Price;
            }
            return totalPrice;
        }

        public void ShowItems()
        {
            Console.WriteLine("Информация обо всех предметах в инвентаре:");
            for (int i = 0;i<index ; i++)
            {
                items[i].DisplayInfo();
            }
        }

    }
}
