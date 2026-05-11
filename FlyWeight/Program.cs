using System.Text;

namespace FlyWeight {
    // This example demonstrates the Flyweight structural pattern.
    // The main idea is to share heavy data, such as graphics, instead of
    // creating a separate copy of that data for every object on a large map.
    internal class Program {
        static void Main(string[] args) {
            // Run a small console simulation so the pattern is visible in action.
            // The player moves around a map whose terrain tiles share flyweights.
            Game game = new Game();
            game.RunDemo();
        }
    }


    // This class represents the heavy part of a game object.
    // For example, a sprite may contain many pixels, textures, or animation data.
    // In the Flyweight pattern, this is the data we want to share.
    public class GameObjectGraphics{
        // The 2D array is a simple placeholder for sprite pixel data.
        // Larger sizes mean more memory is needed for that object's appearance.
        private readonly int[,] m_sprite;

        // A readable name helps the demo print what kind of shared data is used.
        public string Name { get; }

        // PixelCount reads from m_sprite, showing that this object really owns
        // the heavy appearance data.
        public int PixelCount => m_sprite.Length;

        public GameObjectGraphics(string name, int size) {
            Name = name;

            // Create a square sprite of the requested size.
            m_sprite = new int[size, size];
        } 
    } 

    // GameObject is the common base class for objects that can appear on the map.
    // It stores only intrinsic state: data that is the same for all objects of
    // this kind, such as type, symbol, walkability, and shared appearance.
    public abstract class GameObject{
        // The enum gives names to the different kinds of objects in the game.
        // It is useful as a key when looking up shared graphics or objects.
        public enum GameObjectType{
            GRASS, TREE, ROCK, ROAD, ENEMY, PLAYER
        }

        // The type identifies what kind of object this instance represents.
        public GameObjectType Type { get; }

        // The symbol lets the console simulation render the object simply.
        public char Symbol { get; }

        // Movement uses this flag to decide whether the player can enter a tile.
        public bool CanWalkOn { get; }

        // This is the shared appearance data.
        // Many map cells can point to the same GameObject and therefore to the
        // same GameObjectGraphics.
        private readonly GameObjectGraphics m_objectAppearance;

        public GameObjectGraphics Appearance => m_objectAppearance;

        protected GameObject(
            GameObjectType type,
            GameObjectGraphics mObjectAppearance,
            char symbol,
            bool canWalkOn
        ) {
            Type = type;
            Symbol = symbol;
            CanWalkOn = canWalkOn;

            // Store a reference to existing graphics instead of allocating a new
            // sprite for this object.
            m_objectAppearance = mObjectAppearance;
        }

        public override string ToString() {
            return Type.ToString();
        }
    }

    // Tree is a concrete kind of GameObject.
    // It reuses the shared graphics passed into the base constructor.
    public class Tree : GameObject{
        public Tree(GameObjectGraphics mObjectAppearance)
            : base(GameObjectType.TREE, mObjectAppearance, 'T', false) {
        }
        // Tree-specific behavior would go here, such as blocking movement. 
    }

    // Rock is another concrete kind of GameObject.
    // It can share one rock object and one rock graphic with many rock tiles.
    public class Rock : GameObject{
        public Rock(GameObjectGraphics mObjectAppearance)
            : base(GameObjectType.ROCK, mObjectAppearance, '#', false) {
        }
        // Rock-specific behavior would go here, such as being unbreakable.
    }

    // Player is also a GameObject, but it is an actor rather than terrain.
    // Its graphics are still shared, while its position changes during the game.
    public class Player : GameObject{
        // X and Y are extrinsic state: they belong to this player instance and
        // change over time, so they are not part of the shared flyweight data.
        public int X { get; private set; }
        public int Y { get; private set; }

        public Player(GameObjectGraphics mObjectAppearance, int xPosition, int yPosition)
            : base(GameObjectType.PLAYER, mObjectAppearance, '@', false) {
            X = xPosition;
            Y = yPosition;
        }

        public void MoveTo(int xPosition, int yPosition) {
            X = xPosition;
            Y = yPosition;
        }
    }

    // Enemy objects can share the same enemy graphics.
    // This class is not moved in the demo, but it shows the pattern scales to
    // other actors as well.
    public class Enemy : GameObject{
        public Enemy(GameObjectGraphics mObjectAppearance)
            : base(GameObjectType.ENEMY, mObjectAppearance, 'E', false) {
        }
        // Enemy-specific behavior would go here, such as chasing the player.
    }

    // Road tiles can also share graphics.
    // A large road can be made of many cells that point to the same appearance.
    public class Road : GameObject{
        public Road(GameObjectGraphics mObjectAppearance)
            : base(GameObjectType.ROAD, mObjectAppearance, '=', true) {
        }
        // Road-specific behavior would go here, such as allowing faster movement.
    }

    // Grass is the default terrain object used to fill the map.
    // Since there are many grass cells, it is a good Flyweight example.
    public class Grass : GameObject {
        public Grass(GameObjectGraphics mObjectAppearance)
            : base(GameObjectType.GRASS, mObjectAppearance, '.', true) {
        }
        // Grass-specific behavior would go here, such as normal movement cost.
    }


    // Game coordinates the map, the player, and the simulation steps.
    // The important teaching point is that movement changes the player's
    // position, while the terrain objects on the map remain shared flyweights.
    public class Game{
        private readonly GameMap m_map;
        private readonly Player m_player;

        public Game() {
            m_map = new GameMap();
            m_player = m_map.CreatePlayer(0, 0);
        }

        public void RunDemo() {
            Console.WriteLine("Flyweight movement demo");
            Console.WriteLine("Legend: @ player, . grass, = road, T tree, # rock");
            Console.WriteLine();

            PrintState("Starting position");

            // These scripted moves make the program simulatable without waiting
            // for keyboard input. Some moves succeed, and one is blocked by rock.
            var moves = new (int DeltaX, int DeltaY, string Name)[] {
                (1, 0, "move right"),
                (1, 0, "move right"),
                (0, 1, "move down"),
                (0, 1, "move down onto the road"),
                (1, 0, "move right on the road"),
                (1, 0, "try to move into a rock"),
                (0, -1, "move up"),
                (1, 0, "move right around the rock")
            };

            foreach (var move in moves) {
                MovePlayer(move.DeltaX, move.DeltaY, move.Name);
            }
        }

        private void MovePlayer(int deltaX, int deltaY, string actionName) {
            int targetX = m_player.X + deltaX;
            int targetY = m_player.Y + deltaY;

            if (!m_map.IsInside(targetX, targetY)) {
                Console.WriteLine($"{actionName}: blocked by the map border.");
                Console.WriteLine();
                return;
            }

            GameObject targetTile = m_map.GetTile(targetX, targetY);

            if (!targetTile.CanWalkOn) {
                Console.WriteLine($"{actionName}: blocked by {targetTile.Type}.");
                Console.WriteLine();
                return;
            }

            m_player.MoveTo(targetX, targetY);
            PrintState($"{actionName}: player moved onto {targetTile.Type}");
        }

        private void PrintState(string title) {
            Console.WriteLine(title);
            Console.WriteLine($"Player position: ({m_player.X}, {m_player.Y})");
            Console.WriteLine(m_map.RenderViewport(m_player));
            Console.WriteLine();
        }
    }


    // GameMap owns the tiles and the shared graphics/object tables.
    // This is where the Flyweight pattern becomes visible in the example.
    public class GameMap{
        private const int MapWidth = 100;
        private const int MapHeight = 100;

        // A 2D map of object references.
        // Many cells can point to the exact same Grass, Road, Tree, or Rock object.
        private readonly GameObject[,] m_tiles;

        // This dictionary stores the heavy shared data for each object type.
        // One graphics object is created per GameObjectType and reused later.
        private readonly Dictionary<GameObject.GameObjectType, GameObjectGraphics> 
            m_gameObjectGraphics;

        // This dictionary stores the shared flyweight objects used by the map.
        // For example, every grass cell can reference the same Grass instance.
        private readonly Dictionary<GameObject.GameObjectType, GameObject>
            m_gameObjectFlyweights;

        public GameMap() {
            m_gameObjectGraphics = CreateGraphics();
            m_gameObjectFlyweights = CreateFlyweights();

            // The map is a 100 by 100 rectangular array, so it contains
            // 100 * 100 = 10,000 tile positions.
            m_tiles = new GameObject[MapWidth, MapHeight];

            // Create one shared grass object and place a reference to it in
            // every map cell. This is the central Flyweight idea.
            GameObject grass = GetSharedObject(GameObject.GameObjectType.GRASS);

            // LINQ creates every coordinate on the 2D map.
            // Each coordinate receives a reference to the same shared grass object.
            foreach (var position in Enumerable
                .Range(0, MapWidth)
                .SelectMany(xPosition => Enumerable
                    .Range(0, MapHeight)
                    .Select(yPosition => (xPosition, yPosition)))) {
                m_tiles[position.xPosition, position.yPosition] = grass;
            }

            BuildDemoTerrain();
        }

        public Player CreatePlayer(int xPosition, int yPosition) {
            // The player is not shared because its position changes.
            // It still receives shared graphics, which keeps the lesson consistent.
            return new Player(
                m_gameObjectGraphics[GameObject.GameObjectType.PLAYER],
                xPosition,
                yPosition
            );
        }

        public bool IsInside(int xPosition, int yPosition) {
            return xPosition >= 0
                && xPosition < MapWidth
                && yPosition >= 0
                && yPosition < MapHeight;
        }

        public GameObject GetTile(int xPosition, int yPosition) {
            return m_tiles[xPosition, yPosition];
        }

        public string RenderViewport(Player player) {
            const int viewportWidth = 12;
            const int viewportHeight = 6;

            StringBuilder builder = new StringBuilder();

            for (int y = 0; y < viewportHeight; y++) {
                for (int x = 0; x < viewportWidth; x++) {
                    // The player is drawn on top of the terrain.
                    // The terrain object underneath remains unchanged.
                    if (player.X == x && player.Y == y) {
                        builder.Append(player.Symbol);
                    } else {
                        builder.Append(m_tiles[x, y].Symbol);
                    }
                }

                builder.AppendLine();
            }

            return builder.ToString();
        }

        private Dictionary<GameObject.GameObjectType, GameObjectGraphics> CreateGraphics() {
            // Trees have a larger sprite, so sharing it can save memory when
            // many trees appear on the map.
            return new Dictionary<GameObject.GameObjectType, GameObjectGraphics>() {
                { GameObject.GameObjectType.TREE, new GameObjectGraphics("Tree sprite", 100) },

                // Roads, enemies, players, rocks, and grass each get one shared
                // graphics object for their type.
                { GameObject.GameObjectType.ROAD, new GameObjectGraphics("Road sprite", 40) },
                { GameObject.GameObjectType.ENEMY, new GameObjectGraphics("Enemy sprite", 80) },
                { GameObject.GameObjectType.PLAYER, new GameObjectGraphics("Player sprite", 90) },
                { GameObject.GameObjectType.ROCK, new GameObjectGraphics("Rock sprite", 30) },
                { GameObject.GameObjectType.GRASS, new GameObjectGraphics("Grass sprite", 10)}
            };
        }

        private Dictionary<GameObject.GameObjectType, GameObject> CreateFlyweights() {
            // These objects have no map position. Their job is to describe a
            // kind of tile or actor using shared intrinsic data.
            return new Dictionary<GameObject.GameObjectType, GameObject>() {
                {
                    GameObject.GameObjectType.TREE,
                    new Tree(m_gameObjectGraphics[GameObject.GameObjectType.TREE])
                },
                {
                    GameObject.GameObjectType.ROAD,
                    new Road(m_gameObjectGraphics[GameObject.GameObjectType.ROAD])
                },
                {
                    GameObject.GameObjectType.ENEMY,
                    new Enemy(m_gameObjectGraphics[GameObject.GameObjectType.ENEMY])
                },
                {
                    GameObject.GameObjectType.ROCK,
                    new Rock(m_gameObjectGraphics[GameObject.GameObjectType.ROCK])
                },
                {
                    GameObject.GameObjectType.GRASS,
                    new Grass(m_gameObjectGraphics[GameObject.GameObjectType.GRASS])
                }
            };
        }

        private GameObject GetSharedObject(GameObject.GameObjectType type) {
            return m_gameObjectFlyweights[type];
        }

        private void BuildDemoTerrain() {
            // A short road lets the player move through a different walkable tile.
            GameObject road = GetSharedObject(GameObject.GameObjectType.ROAD);
            for (int x = 0; x < 12; x++) {
                SetTile(x, 2, road);
            }

            // Rocks and trees are obstacles. Each placement stores only another
            // reference to an existing shared object.
            SetTile(4, 2, GetSharedObject(GameObject.GameObjectType.ROCK));
            SetTile(7, 1, GetSharedObject(GameObject.GameObjectType.TREE));
            SetTile(7, 2, GetSharedObject(GameObject.GameObjectType.TREE));
            SetTile(7, 3, GetSharedObject(GameObject.GameObjectType.TREE));
        }

        private void SetTile(int xPosition, int yPosition, GameObject gameObject) {
            if (IsInside(xPosition, yPosition)) {
                m_tiles[xPosition, yPosition] = gameObject;
            }
        }
    }
}
