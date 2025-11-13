using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    public  class GrassPokemon:Pokemon
    {
        public GrassPokemon(int level, IList<IAttack> attacks, string name = "GrassPokemon")
            : base(name, level, Abstract.ElementType.FIRE, attacks.AsReadOnly()) { }
    }
}
