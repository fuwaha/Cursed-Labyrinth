namespace _8likeGame.Scripts.Stage
{
    public class StageData
    {
        public int _width { get; private set; }
        public int _height { get; private set; }
        private int[,] mapData;

        public const int TYPE_WALL = 0;
        public const int TYPE_EMPTY = 1;
        public const int TYPE_START = 2;
        public const int TYPE_ROAD = 3;
        public const int TYPE_OFUDAROAD = 4;

        public void InitializeData(int width, int height)
        {
            _width = width;
            _height = height;
            mapData = new int[width, height];
        }

        public void InitializeMap(int width, int height, int defaultTileType)
        {
            InitializeData(width, height);
            for (int x = 0; x < _width; x++)
            {
                for (int y = 0; y < _height; y++)
                {
                    mapData[x, y] = defaultTileType;
                }
            }
        }

        public bool IsInOfRenge(int x, int y)
        {
            if (x >= 0 && x < _width && y >= 0 && y < _height)
            {
                return true;
            }
            return false;
        }

        public void Set(int x, int y, int tileType)
        {
            if (IsInOfRenge(x, y))
            {
                mapData[x, y] = tileType;
            }
        }

        public int Get(int x, int y)
        {
            if (IsInOfRenge(x, y))
            {
                return mapData[x, y];
            }
            return -1; // 範囲外の場合は-1を返す
        }
    }
}
