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
        int GetLevel();
        ElementType GetElementType();
        IList<IAttack> GetAttackList();
     
        // ChangeXXX methods throw if the change would be invalid.

        IPokemonBody ChangeName(string name);
        IPokemonBody ChangeLevel(int level);
        IPokemonBody ChangeElementType(ElementType type);
        bool CanEvolve();
    }
}
