using Pokemon.Item;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Pokemon.Player
{
    public class InventoryElement
    {
        public BaseItem Item { get; private set; }
        public Int32 Count {  get; set; }

        public InventoryElement(BaseItem item, Int32 count)
        {
            this.Item = item;
            this.Count = count;
        }
    }

    public class Inventory
    {
        private List<InventoryElement> _itemList;
        private Character _ownerCharacter;

        public Inventory(Character ownerCharacter)
        {
            _itemList = new List<InventoryElement>();
            this._ownerCharacter = ownerCharacter;
        }

        public void AddItem(BaseItem item, Int32 count)
        {
            foreach (InventoryElement element in _itemList)
            {
                if(element.Item.Name.Equals(item.Name))
                {
                    Console.WriteLine($"인벤토리 : {element.Item.Name} / {element.Count} -> {element.Count + count} 추가됨");
                    element.Count += count;
                    return;
                }
            }

            _itemList.Add(new InventoryElement(item, count));
            Console.WriteLine($"인벤토리 : {item.Name} / {count} 개 추가됨");
        }

        public void UseItem(string itemName)
        {
            var element = _itemList.FirstOrDefault(x => x.Item.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase) && x.Item is IUsable);

            if (element == null)
            {
                Console.WriteLine($"인벤토리 : '{itemName}' 아이템이 없습니다.");
                return;
            }

            var usable = (IUsable)element.Item;
            usable.Use(_ownerCharacter);
            element.Count--;

            if (element.Count <= 0)
                _itemList.Remove(element);

            Console.WriteLine($"인벤토리 : {element.Item.Name} 사용");

            /*
             foreach (var element in _itemList)
                {
                    if (element.Item is IUsable item && element.Item.Name.Equals(itemName))
                    {
                        item.Use(_ownerCharacter);
                        element.Count--;
                        Console.WriteLine($"인벤토리 : {element.Item.Name} 사용");
                    }
                }

            _itemList.RemoveAll(x => x.Count <= 0);
             */
        }

        public void UseItems(string itemName, int count)
        {
            for (int i = 0; i < count; i++)
                UseItem(itemName);
        }

        /* 1. 이 코드로도 가능1 ToList 는 복사본을 생성하는 것, 원본 리스트로 배열을 돌지 않게 해서, 원본 리스트가 배열을 도는 중에 수정되지 않도록 함.
            foreach (InventoryElement element in _itemList.ToList())
            {
                if (element.Item.Name.Equals(itemName) &&  element.Item is IUsable)
                {
                    IUsable item = (IUsable)element.Item;
                    if (item != null)
                    {
                        item.Use(_ownerCharacter);

                        element.Count--;

                        if (element.Count <= 0)
                            _itemList.Remove(element);

                        Console.WriteLine($"인벤토리 : {element.Item.Name} 사용");
                    }
                    else
                    {
                        Console.WriteLine($"{element.Item.Name} 은 IUsable 이 아닙니다");
                    }
                }
            }
            

        /* 2. 이 코드로도 가능2 ToList 는 리스트를 얕은 복사하므로, 비용이 클 수 있다. 따라서, 삭제 로직을 배열 순회가 끝난 후 하도록 한다. (효율적)
        foreach (InventoryElement element in _itemList)
            {
                if (element.Item.Name.Equals(itemName) &&  element.Item is IUsable)
                {
                    IUsable item = (IUsable)element.Item;
                    if (item != null)
                    {
                        item.Use(_ownerCharacter);

                        element.Count--;

                        Console.WriteLine($"인벤토리 : {element.Item.Name} 사용");
                    }
                    else
                    {
                        Console.WriteLine($"{element.Item.Name} 은 IUsable 이 아닙니다");
                    }
                }
            }

            _itemList.RemoveAll(x => x.Count <= 0);
         */

        public void UseAllItem()
        {
            Console.WriteLine("인벤토리 : 모든 아이템 사용");

            foreach (InventoryElement element in _itemList.ToList()) // ToList 로 복사본 만듬. 게임 인벤토리 정도 크기(보통 100개 이하)에서는 복사 비용도 사실상 0에 가까움.
            {
                if (element.Item is IUsable)
                {
                    UseItems(element.Item.Name, element.Count);
                }
            }
        }

        public void ShowAllItemName()
        {
            Console.WriteLine("인벤토리 : 모든 아이템 출력");
            foreach(InventoryElement element in _itemList)
            {
                Console.Write(element.Item.Name);
                if (element.Item is IUsable)
                {
                    Console.Write(" : Usable");
                }
                Console.WriteLine();
            }
        }

    }
}
