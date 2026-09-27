using System;
using System.Collections.Generic;
using UnityEngine;

namespace _8likeGame.Scripts.Item
{
    public class ItemInventory : MonoBehaviour
    {
        //キーアイテムと通常アイテムを分けて管理する
        private List<Item> Inventory = new List<Item>();
        private List<Item> keyItemInventory = new List<Item>();

        //キーアイテムの名前を登録する
        [SerializeField] private List<ItemInfo.ItemName> KeyItemNames = new List<ItemInfo.ItemName>();

        //アイテムを拾ったときに呼ばれるイベント
        public event Action<ItemInfo.ItemName> OnPickUpItem;
        public int GetInventoryCount => Inventory.Count;

        //アイテムを持つ位置
        [SerializeField] private Transform itemHoldPos;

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
        public class Item
        {
            public ItemInfo.ItemName itemName;
            public IItem item;
            public int Count = 0;
        }

        public void AddInventry(GameObject pickUpObj)
        {
            IItem iitem;
            if (!pickUpObj.TryGetComponent<IItem>(out iitem))
                return;

            var itemName = iitem.GetItemName();
            iitem.PickUp();

            //既にスタック用のクラスがインベントリに登録されているか確認
            //キーアイテム確認
            foreach (var keyitemName in KeyItemNames)
            {
                if (keyitemName == itemName)
                {
                    foreach (var item in keyItemInventory)
                    {
                        if (item.itemName == itemName)
                        {
                            //あればスタックする
                            item.Count++;
                            Debug.Log("キーアイテム、" + itemName + "がスタックされました");
                            OnPickUpItem?.Invoke(item.itemName);
                            return;
                        }
                    }
                    //なければ新しく作る
                    keyItemInventory.Add(CreateItemStack(iitem, itemName));
                    Debug.Log("キーアイテムが追加されました");
                    OnPickUpItem?.Invoke(itemName);
                    return;
                }
            }

            //通常アイテム確認
            foreach (var item in Inventory)
            {
                if (itemName == item.itemName)
                {
                    //あればスタックする
                    item.Count++;
                    Debug.Log("アイテム、" + itemName + "がスタックされました");
                    OnPickUpItem?.Invoke(item.itemName);
                    return;
                }
            }
            //なければ新しく作る
            Inventory.Add(CreateItemStack(iitem, itemName));

            //ホールドポジションにセットして、transformを整える
            pickUpObj.transform.SetParent(itemHoldPos);
            pickUpObj.transform.localPosition = Vector3.zero;
            pickUpObj.transform.localRotation = Quaternion.identity;
            pickUpObj.transform.localScale = Vector3.one;

            OnPickUpItem?.Invoke(itemName);
            Debug.Log("アイテムが追加されました");
        }

        private Item CreateItemStack(IItem item, ItemInfo.ItemName itemName)
        {
            Item NewItem = new();
            NewItem.item = item;
            NewItem.itemName = itemName;
            NewItem.Count++;

            return NewItem;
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

            //ライトは数を減らさない
            if (iitem.GetItemName() != ItemInfo.ItemName.Light)
                Inventory[scrollPos].Count--;

            //アイテムの数が0になったらインベントリから削除する
            if (Inventory[scrollPos].Count == 0)
            {
                //アイテムを削除する前に、アイテムのゲームオブジェクトを破棄する
                Destroy(itemHoldPos.GetChild(scrollPos).gameObject);
                Inventory.Remove(Inventory[scrollPos]);
            }
        }
    }
}