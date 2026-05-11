namespace FlyWeight {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Hello, World!");
        }
    }


    public class GameObjectGraphics{
        private int[,] m_sprite;

        public GameObjectGraphics(int size) {
            m_sprite = new int[size, size];
        } 
    }
    

    public class GameObject{
        public enum GameObjectType{
            GRASS, TREE, ROCK, ROAD, ENEMY, PLAYER
        }
        private int m_xPosition;
        private int m_yPosition;
        GameObjectType m_type;
        private GameObjectGraphics m_objectAppearance;

        public GameObject(GameObjectGraphics mObjectAppearance) {
            m_objectAppearance = mObjectAppearance;
        }
    }

    public class Tree : GameObject{
        public Tree(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // GameObject specific behavior 
    }

    public class Rock : GameObject{
        public Rock(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // GameObject specific behavior
    }

    public class Player : GameObject{
        public Player(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // GameObject specific behavior
    }

    public class Enemy : GameObject{
        public Enemy(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // GameObject specific behavior
    }

    public class Road : GameObject{
        public Road(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // GameObject specific behavior
    }
    public class Grass : GameObject {
        public Grass(GameObjectGraphics mObjectAppearance) : base(mObjectAppearance) {
        }
        // GameObject specific behavior
    }



    public class GameMap{
        private GameObject[,] m_tiles;
        private Dictionary<GameObject.GameObjectType, GameObjectGraphics> 
            m_gameObjectGraphics;

        public GameMap() {
            m_tiles = new GameObject[100, 100];
            for (int x = 0; x < 100; x++) {
                for (int y = 0; y < 100; y++) {
                    m_tiles[x, y] = new Grass(m_gameObjectGraphics[GameObject.GameObjectType.GRASS]);
                }
            }
            m_gameObjectGraphics =
                new Dictionary<GameObject.GameObjectType, GameObjectGraphics>() {
                    { GameObject.GameObjectType.TREE, new GameObjectGraphics(100) },
                    { GameObject.GameObjectType.ROAD, new GameObjectGraphics(40) },
                    { GameObject.GameObjectType.ENEMY, new GameObjectGraphics(80) },
                    { GameObject.GameObjectType.PLAYER, new GameObjectGraphics(90) },
                    { GameObject.GameObjectType.ROCK, new GameObjectGraphics(30) },
                    { GameObject.GameObjectType.GRASS ,new GameObjectGraphics(10)}
                };
        }

    }




}
