using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    internal class CharmaleonBehavior: CharmanderBehavior
    {
        public CharmaleonBehavior() :base() { }
        // Showcase different behavior.
        public override IPokemonBody Evolve(IPokemonBody body)
        {
            // no longer evolving, reverting to the root behavior.
            throw new NotImplementedException();
        }
        // Showcase different behavior.
        public override void Attack(IPokemonBody body)
        {
            Console.WriteLine("Charmaleon attack start.");
            base.Attack(body);
            Console.WriteLine("Charmaleon attack end.");
        }
        // Showcase different behavior.
        public override void RandomAttack(IPokemonBody body)
        {
            Console.WriteLine("Charmaleon random attack start.");
            base.RandomAttack(body);
            Console.WriteLine("Charmaleon random attack end.");
        }
        // RaiseLevel will have the same behavior as in the base.

    }
}
