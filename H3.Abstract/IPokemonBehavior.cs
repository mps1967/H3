using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Abstract
{
    public interface IPokemonBehavior
    {
        void Attack(IPokemonBody body);
        void RandomAttack(IPokemonBody body);
        IPokemonBody RaiseLevel(IPokemonBody body);

        // does nothing if evolving is not supported.
        IPokemonBody Evolve(IPokemonBody body);
    }
}
