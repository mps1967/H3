using H3.Abstract;
using H3.Util;
using System.Diagnostics;
using System.Security.Cryptography;

namespace H3
{
    internal class Program
    {
        static private IAttack PerTypeAttack(ElementType elementType, int base_power)
        {
            string name = $"{elementType.ToString()}ATTACK{base_power}";
            return new Attack(name, elementType, base_power);
        }
        static void Continue()
        {
            Console.WriteLine("Press Enter to continue:");
            Console.ReadLine();
            return;
        }
        static void TestPokemon(IPokemon ip)
        {
            Pokemon? p = (Pokemon)ip;
            Debug.Assert(p != null);
            Console.WriteLine($"TestPokemon {p.Name}");
            ip.RaiseLevel();
            ip.RandomAttack();
            if (p is IEvolvable && p is not Charmaleon) TestCanEvolve(ip);
            else TestCannotEvolve(ip);
            ip.RaiseLevel();
            ip.RandomAttack();

        }

        static Charmander? ToCharmander(Pokemon p)
        {
            Charmander? cm = null;
            try
            {
                cm = (Charmander)p;
            }
            catch  // InvalidCastException but any exception is good.
            {
                return null;
            }
            return cm;
        }

        static void TestCannotEvolve(IPokemon ip)
        {
            Pokemon p = (Pokemon)ip;
            Debug.Assert(p != null);
            Console.WriteLine($"TestCannotEvolve {p.Name}");
            Charmander? cm = ToCharmander(p);
            if (cm == null) return;
            try
            {
                cm.Evolve();
            }
            catch(NotImplementedException)
            {
                cm = null;
            }
            Debug.Assert(cm == null);
            ip.RaiseLevel();
            ip.RandomAttack();

        }

        static void TestCanEvolve(IPokemon ip)
        {
            Pokemon? p = (Pokemon)ip;
            Debug.Assert(p != null);
            Console.WriteLine($"TestCanEvolve {p.Name}");
            IEvolvable ev = (IEvolvable)p;
            Debug.Assert(ev != null);
            if (p is Charmaleon) return;
            ev.Evolve();
            ip.RaiseLevel();
            ip.RandomAttack();
            TestCannotEvolve(ip);
            ip.RaiseLevel();
            ip.RandomAttack();
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            string s = "C# is calling from the base class constructor a" +
                " function of the not yet constructed derived class.";
            Console.WriteLine(s);
            Derived1 c2 = new Derived1();
            Continue();
            Console.WriteLine("3 attacks");
            IAttack flamethrower = new Attack(
                name: "Flamethrower",
                type: ElementType.FIRE,
                base_power: 12);
            IAttack ember = new Attack(
                name: "Ember",
                type: ElementType.FIRE,
                base_power: 6);
            IAttack water_attack_6 = PerTypeAttack(ElementType.WATER, 6);
            IAttack water_attack_12 = PerTypeAttack(ElementType.WATER, 12);
            IAttack grass_attack_6 = PerTypeAttack(ElementType.GRASS, 6);
            IAttack grass_attack_12 = PerTypeAttack(ElementType.GRASS, 12);
            List<IAttack> attack_list = new List<IAttack>
            {
                flamethrower,
                ember,
                water_attack_6,
                water_attack_12,
                grass_attack_6,
                grass_attack_12
            };
            IPokemon bulbasaur = new Bulbasaur(1, attack_list);
            IPokemon Charmaleon = new Charmaleon(2, attack_list);
            IPokemon charmander = new Charmander(3, attack_list);
            IPokemon fire_pokemon = new FirePokemon(4, attack_list);
            IPokemon grass_pokemon = new GrassPokemon(5, attack_list);
            IPokemon squirtle = new Squirtle(6, attack_list);
            IPokemon water_pokemon = new WaterPokemon(7, attack_list);
            List<IPokemon> pokemon_list = new List<IPokemon>
            {
                bulbasaur,
                Charmaleon,
                charmander,
                fire_pokemon,
                grass_pokemon,
                squirtle,
                water_pokemon,
            };
            foreach (var ip in pokemon_list) TestPokemon(ip);
            // The pokemons in the list could be evolved so we don't know their state.
            Charmander charmander2 = new Charmander(1, attack_list);
            charmander2.RandomAttack();
            charmander2.Evolve();
            Continue();

            Console.WriteLine("Please note the special behavior of Charmaleon," +
                " different from Charmander even though it is the same object.");
            charmander2.RandomAttack();
            charmander2.Attack();

        }
    }
}