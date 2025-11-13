using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    internal class CharmaleonBody:PokemonBody
    {
        internal CharmaleonBody(IPokemonBody old)
            : base(
                  "Charmaleon",
                  Constants.EvolveLevelStep + old.GetLevel(),
                  old.GetElementType(),
                  old.GetAttackList())
        {
            can_evolve_ = false;
        }
    }
}
