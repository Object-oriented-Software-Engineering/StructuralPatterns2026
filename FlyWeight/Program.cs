namespace FlyWeight {
    // This example demonstrates the Flyweight structural pattern.
    // The main idea is to share heavy data, such as graphics, instead of
    // creating a separate copy of that data for every object on a large map.
    internal class Program {
        static void Main(string[] args) {
            // The sample focuses on the classes below.
            // A real game would create a Game or GameMap object here and run it.
            Console.WriteLine("Hello, World!");
        }
    }


    // This class represents the heavy part of a game object.
    // For example, a sprite may contain many pixels, textures, or animation data.
    // In the Flyweight pattern, this is the data we want to share.
    public class GameObjectGraphics{
        // The 2D array is a simple placeholder for sprite pixel data.
        // Larger sizes mean more memory is needed for that object's appearance.
        private int[,] m_sprite;

        public GameObjectGraphics(int size) {
            // Create a square sprite of the requested size.
            m_sprite = new int[size, size];
        } 
    } 

    // GameObject is the common base class for objects that can appear on the map.
    // Each object receives a GameObjectGraphics object instead of creating its own.
    public class GameObject{
        // The enum gives names to the different kinds of objects in the game.
        // It is useful as a key when looking up shared graphics in a dictionary.
        public enum GameObjectType{
            GRASS, TREE, ROCK, ROAD, ENEMY, PLAYER
        }

        // These fields represent per-object state.
        // In a stricter Flyweight design, position would often be stored outside
        // the shared object, because each map cell has a different position.
        private int m_xPosition;
        private int m_yPosition;

        // The type identifies what kind of object this instance represents.
        GameObjectType m_type;

        // This is the shared appearance data.
        // Many GameObject instances can point to the same GameObjectGraphics.
        private GameObjectGraphics m_objectAppearance;

        public GameObject(GameObjectGraphics mObjectAppearance) {
            // Store a reference to existing graphics instead of allocating a new
            // sprite for this object.
            m_objectAppearance = mObjectAppearance;
        }
    }

    // Tree is a concrete kind of GameObject.
    // It reuses the shared graphics passed into the base constructor.
    public class Tree : GameObject{
        public Tree(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // Tree-specific behavior would go here, such as blocking movement. 
    }

    // Rock is another concrete kind of GameObject.
    // It can share one rock graphic with many rock objects on the map.
    public class Rock : GameObject{
        public Rock(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // Rock-specific behavior would go here, such as being unbreakable.
    }

    // Player is also a GameObject, but normally there is only one player.
    // The pattern still allows the player appearance to be managed consistently.
    public class Player : GameObject{
        public Player(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // Player-specific behavior would go here, such as handling input.
    }

    // Enemy objects can share the same enemy graphics.
    // This is useful when a game has many enemies of the same kind.
    public class Enemy : GameObject{
        public Enemy(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // Enemy-specific behavior would go here, such as chasing the player.
    }

    // Road tiles can also share graphics.
    // A large road can be made of many cells that point to the same appearance.
    public class Road : GameObject{
        public Road(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // Road-specific behavior would go here, such as allowing faster movement.
    }

    // Grass is the default terrain object used to fill the map.
    // Since there are many grass cells, it is a good Flyweight example.
    public class Grass : GameObject {
        public Grass(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // Grass-specific behavior would go here, such as normal movement cost.
    }


    // Game would usually coordinate the map, player, enemies, input, and updates.
    // It is left empty here because the example is focused on Flyweight storage.
    public class Game{

    }


    // GameMap owns the tiles and the shared graphics table.
    // This is where the Flyweight pattern becomes visible in the example.
    public class GameMap{
        // A 2D map of object references.
        // Each cell points to a GameObject, but those objects can share graphics.
        private GameObject[,] m_tiles;

        // This dictionary acts like a simple Flyweight factory/cache.
        // One graphics object is created per GameObjectType and reused later.
        private Dictionary<GameObject.GameObjectType, GameObjectGraphics> 
            m_gameObjectGraphics;

        public GameMap() {
            // The dictionary stores the heavy shared data for each object type.
            // Each grass tile can reuse the same grass graphics instead of
            // creating a new sprite for every position on the map.
            m_gameObjectGraphics =
                new Dictionary<GameObject.GameObjectType, GameObjectGraphics>() {
                    // Trees have a larger sprite, so sharing it can save memory
                    // when many trees appear on the map.
                    { GameObject.GameObjectType.TREE, new GameObjectGraphics(100) },

                    // Roads, enemies, players, rocks, and grass each get one
                    // shared graphics object for their type.
                    { GameObject.GameObjectType.ROAD, new GameObjectGraphics(40) },
                    { GameObject.GameObjectType.ENEMY, new GameObjectGraphics(80) },
                    { GameObject.GameObjectType.PLAYER, new GameObjectGraphics(90) },
                    { GameObject.GameObjectType.ROCK, new GameObjectGraphics(30) },
                    { GameObject.GameObjectType.GRASS, new GameObjectGraphics(10)}
                };

            // The map is a 100 by 100 rectangular array, so it contains
            // 100 * 100 = 10,000 tile positions.
            m_tiles = new GameObject[100, 100];

            // Create one grass object that will be placed in every map cell.
            // This demonstrates the Flyweight idea: the tiles share the same
            // intrinsic data, here the grass graphics, instead of duplicating it.
            GameObject grass = new Grass(m_gameObjectGraphics[GameObject.GameObjectType.GRASS]);

            // LINQ creates a flat sequence of 10,000 references to the same
            // grass object. Array.Copy then copies that flat sequence into the
            // 2D array in row-major order.
            Array.Copy(
                Enumerable.Repeat(grass, 100 * 100).ToArray(),
                m_tiles,
                100 * 100
            );
        }

    }




}
