using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    internal class PokemonBehavior : IPokemonBehavior
    {

        static Random StaticRandom = new Random((int)DateTime.Now.Ticks);
        public PokemonBehavior() { }

        private int ReadAttackIndex(IPokemonBody body)
        {
            int num = 0;
            Console.WriteLine("0. no_attacks");
            foreach (var a in body.GetAttackList())
            {
                ++num;
                Console.WriteLine(a.MenuEntry(num, body.GetLevel()));
            }
            Console.Write("Attack number: ");
            string? choice = Console.ReadLine();
            if (choice == null) return -1;
            choice = choice.Trim();
            if (choice.Length == 0) return -1;
            int ret;
            if (!int.TryParse(choice, out ret)) return -1;
            if (ret < 0) return -1;
            if (ret > num) return -1;
            return ret;
        }
        public virtual void Attack(IPokemonBody body)
        {
            for (int i = 0; i < Constants.MaxInvalidTries; ++i)
            {
                int choice = ReadAttackIndex(body);
                if (choice < 0) continue;
                if (choice == 0) return;
                --choice;
                body.GetAttackList()[choice].Use(body.GetLevel());
                return;
            }
            Console.WriteLine("too many invalid tries");
            return;
        }
        public virtual IPokemonBody RaiseLevel(IPokemonBody body)
        {
            return body.ChangeLevel(Constants.RaiseLevelStep + (body.GetLevel()));
        }

        public virtual void RandomAttack(IPokemonBody body)
        {
            int j = StaticRandom.Next(body.GetAttackList().Count);
            body.GetAttackList()[j].Use(body.GetLevel());
        }

        public virtual IPokemonBody Evolve(IPokemonBody body)
        {
            throw new NotImplementedException();
        }
    }
}
