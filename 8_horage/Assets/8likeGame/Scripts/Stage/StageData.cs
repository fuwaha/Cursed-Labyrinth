namespace _8likeGame.Scripts.Stage
{
    public class StageData
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        private int[,] _mapData;

        public const int TYPE_WALL = 0;
        public const int TYPE_EMPTY = 1;
        public const int TYPE_START = 2;
        public const int TYPE_ROAD = 3;
        public const int TYPE_OFUDAROAD = 4;

        public void InitializeData(int width, int height)
        {
            Width = width;
            Height = height;
            _mapData = new int[width, height];
        }

        public void InitializeMap(int width, int height, int defaultTileType)
        {
            InitializeData(width, height);
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    _mapData[x, y] = defaultTileType;
                }
            }
        }

        public bool IsInRange(int x, int y)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                return true;
            }
            return false;
        }

        public void Set(int x, int y, int tileType)
        {
            if (IsInRange(x, y))
            {
                _mapData[x, y] = tileType;
            }
        }

        public int Get(int x, int y)
        {
            if (IsInRange(x, y))
            {
                return _mapData[x, y];
            }
            return -1; // 範囲外の場合は-1を返す
        }
    }
}
