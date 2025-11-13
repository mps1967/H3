using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    public class Squirtle:WaterPokemon
    {
        public Squirtle(int level, IList<IAttack> attacks, string name = "Squirtle")
            : base(level, attacks.AsReadOnly(), name) { }
    }
}
