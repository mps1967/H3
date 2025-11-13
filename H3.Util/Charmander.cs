using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    public class Charmander:FirePokemon, IEvolvable
    {
        public Charmander(int level, IList<IAttack> attacks, string name = "Charmander")
            : base(level, attacks.AsReadOnly(), name)
        {
            behavior_ = new CharmanderBehavior();
        }

        public void Evolve()
        {
            string old = PokemonBody.whoami(body_);
            // Evolve will throw NotImplementedException if this is a cast
            // back from Charmaleon.
            body_ = behavior_.Evolve(body_);
            behavior_ = new CharmaleonBehavior();
            string now = PokemonBody.whoami(body_);
            Console.WriteLine($"{old} has evolved to {now}.");
        }
    }
}
