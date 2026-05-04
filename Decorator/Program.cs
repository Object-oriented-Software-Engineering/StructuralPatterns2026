namespace Decorator {
    internal class Program {

        private static void ExecuteAttack(string attackerName, IPlayer attacker, string defenderName, IPlayer defender, int baseDamage) {
            int defenderHealthBefore = defender.Health;
            attacker.Shoot(defender, baseDamage);
            int appliedDamage = Math.Max(0, defenderHealthBefore - defender.Health);

            Console.WriteLine($"{attackerName} attacks {defenderName} (base: {baseDamage}) -> dealt: {appliedDamage}");
        }
        static void Main(string[] args) {
            IPlayer player = new MachineGunDecorator(new HeavyArmorDecorator(new Player()));
            IPlayer enemy = new AssaultRifleDecorator(new BallAmmoDecorator(new SimpleArmorDecorator(new Player())));

            var random = new Random();
            int round = 1;

            Console.WriteLine("=== Random Battle Start ===");
            Console.WriteLine($"Player HP: {player.Health} | Enemy HP: {enemy.Health}");
            Console.WriteLine();

            while (player.IsAlive && enemy.IsAlive) {
                bool playerAttacks = random.Next(0, 2) == 0;
                int baseDamage = random.Next(4, 11);

                if (playerAttacks) {
                    ExecuteAttack("Player", player, "Enemy", enemy, baseDamage);
                } else {
                    ExecuteAttack("Enemy", enemy, "Player", player, baseDamage);
                }

                Console.WriteLine($"Round {round} Result => Player HP: {player.Health} | Enemy HP: {enemy.Health}");
                Console.WriteLine(new string('-', 45));
                round++;
            }

            Console.WriteLine(player.IsAlive ? "Winner: Player" : "Winner: Enemy");
            Console.WriteLine("=== Battle End ===");


        }
    }

    public interface IPlayer{
        void Shoot(IPlayer enemy, int damage);
        void GetDamaged(int damage);
        int Health { get; }
        bool IsAlive => Health > 0;
    }

    public class Player : IPlayer{

        int m_life = 100;
        public int Health => m_life;

        public void Shoot(IPlayer enemy, int damage) {
            enemy.GetDamaged(damage);
        }

        public void GetDamaged(int damage) {
            m_life -= damage;
        }
    }

    public abstract class PlayerDecorator : IPlayer{
        private IPlayer m_innerPlayerLayer;
        

        protected PlayerDecorator(IPlayer mInnerPlayerLayer) {
            m_innerPlayerLayer = mInnerPlayerLayer;
        }

        public virtual void Shoot(IPlayer enemy, int damage) {
            m_innerPlayerLayer.Shoot(enemy, damage);
        }

        public virtual void GetDamaged(int damage) {
            m_innerPlayerLayer.GetDamaged(damage);
        }
        public virtual int Health => m_innerPlayerLayer.Health;


    }

    public class AssaultRifleDecorator : PlayerDecorator{
        private int m_damage = 2;

        public AssaultRifleDecorator(IPlayer mInnerPlayerLayer) 
            : base(mInnerPlayerLayer) {
        }

        public override void Shoot(IPlayer enemy, int damage) {
            base.Shoot(enemy, damage+m_damage);
        }
    }

    public class MachineGunDecorator : PlayerDecorator {
        private int m_damage = 4;

        public MachineGunDecorator(IPlayer mInnerPlayerLayer) 
            : base(mInnerPlayerLayer) {
        }

        public override void Shoot(IPlayer enemy, int damage) {
            base.Shoot(enemy, damage + m_damage);
        }
    }

    public class BallAmmoDecorator : PlayerDecorator{
        private int m_damage = 1;

        public BallAmmoDecorator(IPlayer mInnerPlayerLayer) 
            : base(mInnerPlayerLayer) {
        }

        public override void Shoot(IPlayer enemy, int damage) {
            base.Shoot(enemy, damage + m_damage);
        }
    }

    public class ArmorPiercingDecorator : PlayerDecorator{
        private int m_damage = 1;

        public ArmorPiercingDecorator(IPlayer mInnerPlayerLayer)
            : base(mInnerPlayerLayer) {
        }

        public override void Shoot(IPlayer enemy, int damage) {
            base.Shoot(enemy, damage + m_damage);
        }
    }

    public class SimpleArmorDecorator : PlayerDecorator {
        private int m_armor = 1;

        public SimpleArmorDecorator(IPlayer mInnerPlayerLayer) 
            : base(mInnerPlayerLayer) {
        }

        public override void GetDamaged(int damage) {
            base.GetDamaged(damage - m_armor);
        }
    }

    public class HeavyArmorDecorator : PlayerDecorator{
        private int m_armor = 2;

        public HeavyArmorDecorator(IPlayer mInnerPlayerLayer) 
            : base(mInnerPlayerLayer) {
        }

        public override void GetDamaged(int damage) {
            base.GetDamaged(damage - m_armor);
        }
    }
}
