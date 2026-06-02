using System;
using System.Collections.Generic;
using UnityEngine;

namespace _8likeGame.Scripts.Item
{
    public class ItemInventory : MonoBehaviour
    {
        private List<ItemStack> Inventory = new List<ItemStack>();
        private List<ItemStack> keyItemInventory = new List<ItemStack>();
        [SerializeField] private List<ItemInfo.ItemName> KeyItemNames = new List<ItemInfo.ItemName>();
        public event Action<ItemInfo.ItemName> OnPickUpItem;
        public int GetInventoryCount => Inventory.Count;

        void OnDisable()
        {
            Inventory.Clear();
        }

        public int GetItemCount(ItemInfo.ItemName itemName)
        {
            foreach (var itemStack in Inventory)
            {
                if (itemStack.itemName == itemName)
                    return itemStack.Count;
            }

            foreach (var itemStack in keyItemInventory)
            {
                if (itemStack.itemName == itemName)
                    return itemStack.Count;
            }
            
            return 0;
        }

        //アイテムスタック用のクラス
        public class ItemStack
        {
            public ItemInfo.ItemName itemName;
            public IItem item;
            public int Count = 0;
        }

        public void AddInventry(GameObject Item)
        {
            var item = Item.GetComponent<IItem>();
            if (item == null)
                return;

            var itemName = item.GetItemName();
            item.PickUp();

    //---------既にスタック用のクラスがインベントリに登録されているか確認-----------//

            //キーアイテム確認
            foreach (var keyitemName in KeyItemNames)
            {
                if (keyitemName == itemName)
                {
                    foreach (var itemstack in keyItemInventory)
                    {
                        if (itemstack.itemName == itemName)
                        {
                            //あればスタックする
                            itemstack.Count++;
                            Debug.Log("キーアイテム、" + itemName + "がスタックされました");
                            OnPickUpItem?.Invoke(itemstack.itemName);
                            return;
                        }
                    }
                    //なければ新しく作る
                    keyItemInventory.Add(CreateItemStack(item, itemName));
                    Debug.Log("キーアイテムが追加されました");
                    OnPickUpItem?.Invoke(itemName);
                    return;
                }
            }

            //通常アイテム確認
            foreach (var itemstack in Inventory)
            {
                if (itemName == itemstack.itemName)
                {
                    //あればスタックする
                    itemstack.Count++;
                    Debug.Log("アイテム、" + itemName + "がスタックされました");
                    OnPickUpItem?.Invoke(itemstack.itemName);
                    return;
                }
            }
            //なければ新しく作る
            Inventory.Add(CreateItemStack(item, itemName));
            OnPickUpItem?.Invoke(itemName);
            Debug.Log("アイテムが追加されました");
        }

        private ItemStack CreateItemStack(IItem item, ItemInfo.ItemName itemName)
        {
            ItemStack NewItemStack = new();
            NewItemStack.item = item;
            NewItemStack.itemName = itemName;
            NewItemStack.Count++;

            return NewItemStack;
        }

        //PlayerControllで実行
        public void UseItem(int scrollPos)
        {
            //そもそもインベントリにアイテムがない場合は何もしない
            if (Inventory.Count == 0)
                return;

            //スクロール位置がインベントリをはみ出さないようにする
            if (scrollPos < 0 || scrollPos >= Inventory.Count)
                return;
                
            IItem iitem = Inventory[scrollPos].item;
            iitem.Use();
            Inventory[scrollPos].Count--;

            if (Inventory[scrollPos].Count == 0)
                Inventory.Remove(Inventory[scrollPos]);
        }
    }
}