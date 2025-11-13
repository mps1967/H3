using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    public class WaterPokemon:Pokemon
    {
        public WaterPokemon(int level, IList<IAttack> attacks, string name = "WaterPokemon")
            : base(name, level, Abstract.ElementType.WATER, attacks.AsReadOnly()) { }
    }
}
