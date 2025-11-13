using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    internal class CharmanderBehavior: PokemonBehavior
    {
        public CharmanderBehavior() : base() {}
        public override IPokemonBody Evolve(IPokemonBody body)
        {
            // If CanEvolve is flase, a Charmaleon was cast back
            // to a Charmander and Evolve was called again, which is an abuse.
            // So I have no regrets about throwing this exception in order to stop the abuse.
            if (!body.CanEvolve()) throw new NotImplementedException();
            return new CharmaleonBody(body);
        }
    }
}
