namespace _8likeGame.Scripts.Item
{
    //アイテム類は全部これ継承（キーアイテムも含めて）
    public interface IItem
    {
        ItemInfo.ItemName GetItemName();
        void PickUp();
        void Use();
    }

    //アイテム名
    public class ItemInfo
    {
        public enum ItemName
        {
            None,
            Ofuda,
            Light,
        }
    }
}
