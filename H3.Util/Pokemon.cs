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
    public class Pokemon : IPokemon
    {
        protected IPokemonBody body_;
        protected IPokemonBehavior behavior_;
        public Pokemon(string name, int level, ElementType element_type, IList<IAttack> attacks) 
        {
            body_ = new PokemonBody(name, level, element_type, attacks);
            behavior_ = new PokemonBehavior();
        }
        public void Attack()
        {
            behavior_.Attack(body_);
        }

        public void RaiseLevel()
        {
            string old = PokemonBody.whoami(body_);
            body_ = behavior_.RaiseLevel(body_);
            string now = PokemonBody.whoami(body_);
            Console.WriteLine($"{old}-->{now}");
        }

        public void RandomAttack()
        {
            behavior_.RandomAttack(body_);
        }
        public string Name 
        {
            get => body_.GetName();
            set { body_ = body_.ChangeName(value); }
        }
        public int Level
        {
            get => body_.GetLevel();
            set {  body_ = body_.ChangeLevel(value); }
        }
        public ElementType Type
        {
            get => body_.GetElementType();
            set { body_ = body_.ChangeElementType(value); }
        }
    }
}
