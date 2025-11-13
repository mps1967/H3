using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    public class Bulbasaur:GrassPokemon
    {
        public Bulbasaur(int level, IList<IAttack> attacks, string name = "Bulbasaur")
            : base(level, attacks.AsReadOnly(), name) { }
    }
}
