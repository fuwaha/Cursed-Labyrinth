using System;
using System.Collections.Generic;
using UnityEngine;

namespace _8likeGame.Scripts.Item
{
    public class ItemInventory : MonoBehaviour
    {
        //キーアイテムと通常アイテムを分けて管理する
        private List<ItemStack> _inventory = new List<ItemStack>();
        private List<ItemStack> _keyItemInventory = new List<ItemStack>();

        //キーアイテムの名前を登録する
        [SerializeField] private List<ItemInfo.ItemName> _keyItemNames = new List<ItemInfo.ItemName>();

        //アイテムを拾ったときに呼ばれるイベント
        public event Action<ItemInfo.ItemName> OnPickUpItem;
        public int GetInventoryCount => _inventory.Count;

        //アイテムを持つ位置
        [SerializeField] private Transform _itemHoldPos;

        void OnDisable()
        {
            _inventory.Clear();
        }

        public int GetItemCount(ItemInfo.ItemName itemName)
        {
            foreach (var itemStack in _inventory)
            {
                if (itemStack.ItemName == itemName)
                    return itemStack.Count;
            }

            foreach (var itemStack in _keyItemInventory)
            {
                if (itemStack.ItemName == itemName)
                    return itemStack.Count;
            }

            return 0;
        }

        //アイテムスタック用のクラス
        public class ItemStack
        {
            public ItemInfo.ItemName ItemName { get; set; }
            public IItem ItemComponent { get; set; }
            public int Count { get; set; } = 0;
        }

        public void AddInventory(GameObject pickUpObj)
        {
            IItem iitem;
            if (!pickUpObj.TryGetComponent<IItem>(out iitem))
                return;

            var itemName = iitem.GetItemName();
            iitem.PickUp();

            //既にスタック用のクラスがインベントリに登録されているか確認
            //キーアイテム確認
            foreach (var keyitemName in _keyItemNames)
            {
                if (keyitemName == itemName)
                {
                    foreach (var itemStack in _keyItemInventory)
                    {
                        if (itemStack.ItemName == itemName)
                        {
                            //あればスタックする
                            itemStack.Count++;
                            Debug.Log("キーアイテム、" + itemName + "がスタックされました");
                            OnPickUpItem?.Invoke(itemStack.ItemName);
                            return;
                        }
                    }
                    //なければ新しく作る
                    _keyItemInventory.Add(CreateItemStack(iitem, itemName));
                    Debug.Log("キーアイテムが追加されました");
                    OnPickUpItem?.Invoke(itemName);
                    return;
                }
            }

            //通常アイテム確認
            foreach (var itemStack in _inventory)
            {
                if (itemName == itemStack.ItemName)
                {
                    //あればスタックする
                    itemStack.Count++;
                    Debug.Log("アイテム、" + itemName + "がスタックされました");
                    OnPickUpItem?.Invoke(itemStack.ItemName);
                    return;
                }
            }
            //なければ新しく作る
            _inventory.Add(CreateItemStack(iitem, itemName));

            //ホールドポジションにセットして、transformを整える
            pickUpObj.transform.SetParent(_itemHoldPos);
            pickUpObj.transform.localPosition = Vector3.zero;
            pickUpObj.transform.localRotation = Quaternion.identity;
            pickUpObj.transform.localScale = Vector3.one;

            OnPickUpItem?.Invoke(itemName);
            Debug.Log("アイテムが追加されました");
        }

        private ItemStack CreateItemStack(IItem item, ItemInfo.ItemName itemName)
        {
            ItemStack newItem = new();
            newItem.ItemComponent = item;
            newItem.ItemName = itemName;
            newItem.Count++;

            return newItem;
        }

        //PlayerControlで実行
        public void UseItem(int scrollPos)
        {
            //そもそもインベントリにアイテムがない場合は何もしない
            if (_inventory.Count == 0)
                return;

            //スクロール位置がインベントリをはみ出さないようにする
            if (scrollPos < 0 || scrollPos >= _inventory.Count)
                return;

            IItem iitem = _inventory[scrollPos].ItemComponent;
            iitem.Use();

            //ライトは数を減らさない
            if (iitem.GetItemName() != ItemInfo.ItemName.Light)
                _inventory[scrollPos].Count--;

            //アイテムの数が0になったらインベントリから削除する
            if (_inventory[scrollPos].Count == 0)
            {
                //アイテムを削除する前に、アイテムのゲームオブジェクトを破棄する
                Destroy(_itemHoldPos.GetChild(scrollPos).gameObject);
                _inventory.Remove(_inventory[scrollPos]);
            }
        }
    }
}
