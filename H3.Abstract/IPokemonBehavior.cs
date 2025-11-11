using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Abstract
{
    public interface IPokemonBehavior
    {
        void Attack(ref IPokemonBody body);
        void RandomAttack(ref IPokemonBody body);
        void RaiseLevel(ref IPokemonBody body);

        // does nothing if evolving is not supported.
        void Evolve(ref IPokemonBody body);
    }
}
