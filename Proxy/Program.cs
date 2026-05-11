namespace Proxy; // Groups all classes in this example under the Proxy namespace.

internal class Program // Defines the console application's entry-point class.
{
    private static void Main() // Starts the executable demo.
    {
        Console.WriteLine("Proxy pattern demo: preexisting game objects are updated only when useful."); // Announces the design pattern and the scenario.
        Console.WriteLine(); // Adds a blank line so the output is easier to read.

        // The real game objects already exist before the proxy is introduced.
        var player = new GameObject("Player", isActive: true, isVisibleToPlayer: true); // Active and visible: the proxy should allow the update.
        var treasureChest = new GameObject("Treasure Chest", isActive: true, isVisibleToPlayer: false); // Active but invisible: the proxy should block the update.
        var sleepingEnemy = new GameObject("Sleeping Enemy", isActive: false, isVisibleToPlayer: true); // Visible but inactive: the proxy should block the update.
        var hiddenTrap = new GameObject("Hidden Trap", isActive: false, isVisibleToPlayer: false); // Inactive and invisible: the proxy should block the update.

        var gameLoop = new GameLoop(); // Creates the client that will use game objects only through their shared interface.
        gameLoop.AddGameObject(new GameObjectProxy(player)); // Adds a proxy instead of adding the player directly.
        gameLoop.AddGameObject(new GameObjectProxy(treasureChest)); // Adds a proxy that can decide whether the treasure chest should be updated.
        gameLoop.AddGameObject(new GameObjectProxy(sleepingEnemy)); // Adds a proxy that can protect an inactive object from unnecessary work.
        gameLoop.AddGameObject(new GameObjectProxy(hiddenTrap)); // Adds a proxy for an object that currently fails both update conditions.

        Console.WriteLine("Frame 1: only active objects visible to the player are updated."); // Explains the first frame's expected rule.
        gameLoop.RunFrame(); // Runs one frame without the loop knowing which objects will actually update.

        Console.WriteLine(); // Separates the first frame from the state changes.
        Console.WriteLine("The player turns toward the treasure chest, and the enemy wakes up."); // Describes changes in world state.
        treasureChest.SetVisibleToPlayer(true); // Makes the treasure chest satisfy the visibility condition.
        sleepingEnemy.SetActive(true); // Makes the enemy satisfy the activity condition.

        Console.WriteLine(); // Separates the state changes from the next frame.
        Console.WriteLine("Frame 2: the treasure chest is now visible, and the enemy is now active."); // Explains why more updates should be allowed now.
        gameLoop.RunFrame(); // Runs another frame using the same client code as before.

        Console.WriteLine(); // Separates the second frame from the next state changes.
        Console.WriteLine("The player walks away from the enemy, and the hidden trap becomes active."); // Describes a new combination of states.
        sleepingEnemy.SetVisibleToPlayer(false); // Keeps the enemy active but removes it from the player's view.
        hiddenTrap.SetActive(true); // Makes the trap active while it remains invisible.

        Console.WriteLine(); // Separates the final state changes from the final frame.
        Console.WriteLine("Frame 3: active but invisible objects are still protected from updates."); // Highlights that activity alone is not enough.
        gameLoop.RunFrame(); // Runs the final frame to show the proxy enforcing both conditions again.
    }
}

public interface IGameObjectOperation // Declares the common contract shared by real objects and proxies.
{
    void Update(); // Defines the operation that client code wants to perform each frame.
}

public sealed class GameObject : IGameObjectOperation // Represents the real object that contains the actual game behavior.
{
    public GameObject(string name, bool isActive, bool isVisibleToPlayer) // Constructs a preexisting object with its initial state.
    {
        Name = name; // Stores the object's readable identity for output and proxy decisions.
        IsActive = isActive; // Stores whether the object is currently participating in the game world.
        IsVisibleToPlayer = isVisibleToPlayer; // Stores whether the player can currently see the object.

        Console.WriteLine($"Created {Name}: active={IsActive}, visible={IsVisibleToPlayer}"); // Prints the initial state so the scenario is traceable.
    }

    public string Name { get; } // Exposes the name so the proxy can explain which object it checks.
    public bool IsActive { get; private set; } // Exposes activity for proxy checks while keeping state changes controlled.
    public bool IsVisibleToPlayer { get; private set; } // Exposes visibility for proxy checks while keeping state changes controlled.

    public void SetActive(bool isActive) // Provides a controlled way to change the object's activity state.
    {
        IsActive = isActive; // Updates the real object's activity state.
        Console.WriteLine($"{Name} active state changed to {IsActive}."); // Prints the change so later proxy decisions make sense.
    }

    public void SetVisibleToPlayer(bool isVisibleToPlayer) // Provides a controlled way to change the object's visibility state.
    {
        IsVisibleToPlayer = isVisibleToPlayer; // Updates whether the object is inside the player's current view.
        Console.WriteLine($"{Name} visibility changed to {IsVisibleToPlayer}."); // Prints the change so the next frame is easy to interpret.
    }

    public void Update() // Performs the real operation after the proxy allows access.
    {
        Console.WriteLine($"    {Name} performs animation, physics, and AI update."); // Represents the expensive behavior the proxy may prevent.
    }
}

public sealed class GameObjectProxy : IGameObjectOperation // Represents the proxy that controls access to a real GameObject.
{
    private readonly GameObject _gameObject; // Stores the existing object being protected by the proxy.

    public GameObjectProxy(GameObject gameObject) // Receives a real object that already exists in the game world.
    {
        _gameObject = gameObject; // Keeps a reference so the proxy can inspect state and forward valid calls.
    }

    public void Update() // Implements the same operation as GameObject so clients can use both uniformly.
    {
        Console.WriteLine($"Proxy checks {_gameObject.Name}."); // Shows that the proxy intercepts the update request first.

        if (!_gameObject.IsActive) // First access rule: inactive objects should not execute frame behavior.
        {
            Console.WriteLine($"    {_gameObject.Name} is inactive, so update is blocked."); // Explains why the call is not forwarded.
            return; // Stops here so the real object's Update method is not called.
        }

        if (!_gameObject.IsVisibleToPlayer) // Second access rule: invisible objects are skipped even if they are active.
        {
            Console.WriteLine($"    {_gameObject.Name} is active but invisible, so update is blocked."); // Distinguishes visibility blocking from activity blocking.
            return; // Stops here because the object fails the visibility condition.
        }

        _gameObject.Update(); // Forwards the call only when the object is both active and visible.
    }
}

public sealed class GameLoop // Represents the client that repeatedly asks objects to update.
{
    private readonly List<IGameObjectOperation> _gameObjects = new(); // Stores interface references, so each item may be a real object or a proxy.

    public void AddGameObject(IGameObjectOperation gameObject) // Accepts any object that satisfies the shared update contract.
    {
        _gameObjects.Add(gameObject); // Adds the object without checking whether it is a proxy or a real game object.
    }

    public void RunFrame() // Simulates one game-loop frame.
    {
        foreach (var gameObject in _gameObjects) // Visits every registered object through the common interface.
        {
            gameObject.Update(); // Calls Update uniformly while each proxy decides whether to forward the call.
        }
    }
}
