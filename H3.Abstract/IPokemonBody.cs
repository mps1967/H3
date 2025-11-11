using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace H3.Abstract
{
    public interface IPokemonBody
    {
        string GetName();
        void SetName(string name);
        int GetLevel();
        void SetLevel(int level);
        ElementType GetElementType();
        void SetElementType(ElementType elementType);
        IList<IAttack> GetAttackList();
        void SetAttackList(IList<IAttack> attackList);
    }
}
