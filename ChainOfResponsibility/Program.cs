namespace ChainOfResponsibility {
    internal class Program {

        private static void RunRandomBattle(
            IHealthHandler playerEntry,
            PlayerHealth playerHealth,
            IHealthHandler enemyEntry,
            PlayerHealth enemyHealth) {
            Random random = Random.Shared;
            int round = 1;

            Console.WriteLine("=== Random Battle Start ===");

            while (playerHealth.IsAlive && enemyHealth.IsAlive && round <= 25) {
                Console.WriteLine($"\n--- Round {round} ---");

                // Player turn
                if (random.Next(100) < 75) {
                    int damage = random.Next(5, 21);
                    Console.WriteLine($"Player attacks enemy for {damage} damage.");
                    enemyEntry.HealthAdjust(-damage);
                } else {
                    int heal = random.Next(3, 11);
                    Console.WriteLine($"Player uses heal for {heal}.");
                    playerEntry.HealthAdjust(heal);
                }

                if (!enemyHealth.IsAlive) {
                    break;
                }

                // Enemy turn
                if (random.Next(100) < 85) {
                    int damage = random.Next(4, 18);
                    Console.WriteLine($"Enemy attacks player for {damage} damage.");
                    playerEntry.HealthAdjust(-damage);
                } else {
                    int heal = random.Next(2, 8);
                    Console.WriteLine($"Enemy heals for {heal}.");
                    enemyEntry.HealthAdjust(heal);
                }

                Console.WriteLine($"Status => Player: {playerHealth.CurrentHealth} HP | Enemy: {enemyHealth.CurrentHealth} HP");
                round++;
            }

            Console.WriteLine("\n=== Battle Result ===");
            if (playerHealth.IsAlive && !enemyHealth.IsAlive) {
                Console.WriteLine("Player wins.");
            } else if (!playerHealth.IsAlive && enemyHealth.IsAlive) {
                Console.WriteLine("Enemy wins.");
            } else {
                Console.WriteLine("Draw.");
            }
        }
        static void Main(string[] args) {
            IHealthHandler playerHealth = new PlayerHealth();
            IHealthHandler armor = new SimpleArmor();
            IHealthHandler powerUp = new PowerUp();
            armor.SetNextArmor(powerUp);
            powerUp.SetNextArmor(playerHealth);

            IHealthHandler enemyHealth = new PlayerHealth();
            IHealthHandler enemyArmor = new SimpleArmor();
            enemyArmor.SetNextArmor(enemyHealth);

            RunRandomBattle(armor, playerHealth as PlayerHealth,
                            enemyArmor, enemyHealth as PlayerHealth);



        }

    }

    public interface IHealthHandler {
        void HealthAdjust(int variation);
        void SetNextArmor(IHealthHandler next);
        IHealthHandler M_NextHandler { get; }
    }

    public abstract class HealthHandler : IHealthHandler {
        IHealthHandler m_next = null;

        public abstract void HealthAdjust(int variation);

        public void SetNextArmor(IHealthHandler next) {
            if (m_next != null) {
                if (next is HealthHandler __next) {
                    __next.M_NextHandler = m_next;
                    m_next = next;
                }
            } else {
                m_next = next;
            }
        }

        public IHealthHandler M_NextHandler {
            get => m_next;
            protected set => m_next = value ?? throw new ArgumentNullException(nameof(value));
        }
    }

    public class SimpleArmor : HealthHandler {
        int m_armorStrength = 3;

        public override void HealthAdjust(int variation) {
            if (variation < 0) {
                int reducedDamage = variation + m_armorStrength;
                if (reducedDamage > 0) {
                    // Suppress forwarding damage if armor completely absorbs it
                    Console.WriteLine($"Simple Armor absorbs all damage of {variation}");
                    return;
                } else {
                    // Forward remaining damage if armor is not sufficient to absorb it
                    Console.WriteLine($"Simple Armor reduces damage from {variation} to {reducedDamage}");
                    variation = reducedDamage;
                    M_NextHandler?.HealthAdjust(variation);
                }
            } else {
                // For healing or positive adjustments, simply forward it
                M_NextHandler?.HealthAdjust(variation);
            }
        }
    }

    public class PowerUp : HealthHandler {
        int m_healAmount = 5;
        public override void HealthAdjust(int variation) {
            if (variation > 0) {
                int increasedHeal = variation + m_healAmount;
                Console.WriteLine($"PowerUp increases healing from {variation} to {increasedHeal}");
                variation = increasedHeal;
            }
            M_NextHandler?.HealthAdjust(variation);
        }
    }

    public class PlayerHealth : HealthHandler{
        int m_health = 100;

        public bool IsAlive => m_health > 0;
        public int CurrentHealth => m_health;

        public override void HealthAdjust(int variation) {
            m_health += variation;
            if (m_health > 0) {
                return;
            }
            else {
                Console.WriteLine("Player has died.");
            }
            Console.WriteLine($"Player health adjusted by {variation}. Current health: {m_health}");
        }
    }
}
