using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Abstract
{
    public interface IAttack
    {
        string MenuEntry(int num, int level);
        void Use(int level);
    }
}
