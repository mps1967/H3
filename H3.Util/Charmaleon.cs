using H3.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    public class Charmaleon:Charmander
    {
        public Charmaleon( int level, IList<IAttack> attacks, string name="Charmaleon")
            : base(level, attacks.AsReadOnly(), name)
        {
            behavior_ = new CharmaleonBehavior();
        }
    }
}
