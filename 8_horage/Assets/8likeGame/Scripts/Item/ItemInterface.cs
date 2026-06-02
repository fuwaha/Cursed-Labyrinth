namespace _8likeGame.Scripts.Item
{
    public interface IItem
    {
        ItemInfo.ItemName GetItemName();
        void PickUp();
        void Use();
    }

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
