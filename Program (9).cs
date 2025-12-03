using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Item[] items = new Item[2];
            for (int i = 0; i < items.Length; i++)
            {
                Console.WriteLine($"Введите информацию для {i + 1}");
                Console.WriteLine("Введите название:");
                string name = Console.ReadLine();
                Console.WriteLine("Введите цену:");
                int price;
                while (!int.TryParse(Console.ReadLine(), out price))
                {
                    Console.WriteLine("Неверно,введите целое число");
                }
                Console.WriteLine("Введите вес:");
                float weight;
                while (!float.TryParse(Console.ReadLine(), out weight))
                {
                    Console.WriteLine("Неверно,введите число");
                }
                items[i] = new Item(name, price, weight);
            }
            Console.WriteLine("Информация о предметах:");
            for (int i = 0; i < items.Length; i++)
            {
                items[i].DisplayInfo();
            }


            Console.WriteLine("Создай инвентарь игрока");
            Console.Write("Введите максимальную вес инвентаря: ");
            float maxWeight;
            while (!float.TryParse(Console.ReadLine(), out maxWeight))
            {
                Console.WriteLine("Неверно,введите число");
            }
            Console.Write("Введите максимальное количество предметов в инвентаре: ");
            int maxItems;
            while (!int.TryParse(Console.ReadLine(), out maxItems))
            {
                Console.WriteLine("Неверно,введите целое число");
            }
            PlayerInventory inventory = new PlayerInventory(maxItems, maxWeight);

            for (int i = 0; i < maxItems; i++)
            {
                Console.WriteLine($"Введите информацию для {i + 1}");
                Console.WriteLine("Введите название:");
                string name = Console.ReadLine();
                Console.WriteLine("Введите цену:");
                int price;
                while (!int.TryParse(Console.ReadLine(), out price))
                {
                    Console.WriteLine("Неверно,введите целое число");
                }
                Console.WriteLine("Введите вес:");
                float weight;
                while (!float.TryParse(Console.ReadLine(), out weight))
                {
                    Console.WriteLine("Неверно,введите число");
                }
                Item newItem = new Item(name, price, weight);
                inventory.AddItem(newItem);
            }
            Console.WriteLine($"Общий вес инвентаря: {inventory.GetTotalWeight()}");


            Console.WriteLine("Создание игрока");
            Console.WriteLine("Введите имя игрока");
            string nameplayer = Console.ReadLine();
            Player player = new Player(nameplayer, inventory);

            Console.WriteLine("Сколько предметов добавить в инвентарь?");
            int playerItemsCount;
            while (!int.TryParse(Console.ReadLine(), out playerItemsCount))
            {
                Console.WriteLine("Неверно,введите целое число");
            }

            for (int i = 0; i < playerItemsCount; i++)
            {
                Console.WriteLine($"Введите данные для предмета {i + 1}:");
                Console.WriteLine("Введите название:");
                string name = Console.ReadLine();
                Console.WriteLine("Введите цену:");
                int price;
                while (!int.TryParse(Console.ReadLine(), out price))
                {
                    Console.WriteLine("Неверно,введите целое число");
                }
                Console.WriteLine("Введите вес:");
                float weight;
                while (!float.TryParse(Console.ReadLine(), out weight))
                {
                    Console.WriteLine("Неверно,введите число");
                }
                Item playerItem = new Item(name, price, weight);
                player.PickUpItem(playerItem);
            }

            player.ShowInventory();
            














        }
    }
}
