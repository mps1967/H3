using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    // A pokemon has 2 parts, body and behavior. In evolution the behavior changes and it can then change the body as it sees fit.
    // The pokemon body only has data validation functionality.
    // the pokemon behavior interface takes the body as argument in all methods which correspond to the pokemon methods.
    // the behavior classes will be internal to H3.Util, the pokemon classes will be public.
    public class Pokemon
    {
        public Pokemon(string name, int level, ElementType type, List<Attack> attacks)
        {
            if (name.Length < 2 || name.Length > 15) throw new ArgumentOutOfRangeException(nameof(name));
            if (level < 1) throw new ArgumentOutOfRangeException(nameof(level));
            if (attacks.Count < 1) throw new ArgumentOutOfRangeException(nameof(attacks));  // Attack() requirement.
            name_ = name;
            level_  = level;
            type_ = type;
            Attacks = attacks;
            seed_ = (int)DateTime.Now.Ticks;
            random_ = new Random(seed_);
        }
        private string name_;
        private int level_;
        private ElementType type_;

        //virtual GetXXX methods covering evolved pokemons.
        virtual public string GetName() { return name_; }
        virtual public int GetLevel() { return level_; }
        virtual public ElementType GetElementType() { return type_; }
        public string Name {  get { return GetName(); } }
        public int Level { get { return GetLevel(); } }
        public ElementType Type { get => GetElementType(); }
        public List<Attack> Attacks { get; private set; }
        private int seed_;
        private Random random_;

        private string AttackMenuEntry(int i, Attack a)
        {
            int power = a.BasePower + Level;
            return $"{i}. {a.Name}_{a.Type.ToString()}_{power}";
        }

        private int AttackIndex()
        {
            int i = 0;
            foreach (Attack a in Attacks)
            {
                ++i;
                Console.WriteLine(AttackMenuEntry(i, a));
            }
            Console.Write("Attack number:");
            string? choice = Console.ReadLine();
            if (choice == null)
            {
                Console.WriteLine("empty input!");
                return -1;
            }
            choice = choice.Trim();
            int ret = int.Parse(choice);
            if (ret < 0 || ret >= Attacks.Count) {
                Console.WriteLine("bad input!");
                return -1;
            }
            return ret;
        }

        virtual public void Attack()
        {
            for (int i = 0; i < 10; ++i)
            {
                int choice = AttackIndex();
                if (choice < 0) continue;
                Attacks[choice].Use(Level);
            }
            Console.WriteLine("too many invalid tries!");  // no exception, stay in the program.
            return;
        }

        virtual public void RaiseLevel()
        {
            level_ += 1;
            Console.WriteLine($"{Name} has now level {Level}");
        }

        virtual public void RandomAttack()
        {
            Debug.Assert(Attacks.Count > 0);
            int n = random_.Next(Attacks.Count);
            var a = Attacks[n];
            a.Use(Level);
        }
    }
}
