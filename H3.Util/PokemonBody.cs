using H3.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace H3.Util
{
    internal class PokemonBody : IPokemonBody
    {
        private string name_;
        private int level_;
        private ElementType element_type_;
        private IList<IAttack> attacks_;

        public string Name { get => GetName(); set { SetName(value); } }
        public int Level { get =>GetLevel(); set { SetLevel(value); } }
        public ElementType Type { get=>GetElementType(); set => SetElementType(value); }
        public IList<IAttack> Attacks {  get => GetAttackList(); set => SetAttackList(value); }
        public PokemonBody(string name, int level, ElementType element_type, IList<IAttack> attacks)
        {
            // We should not call virtualmethods in the constructor.
            // C++ compiles calls to virtual methods in the constructor and destructor as non-virtual.
            // visual studio complains that name_ and attacks may be null when exiting constructor.
            // this may only be true if the calls to interface functions are through the virtual functions which may refer to incompletely constructed objects.
            name_ = name;
           level_ = level;
            element_type_ = element_type;
            attacks_ = attacks;
            Debug.Assert(name_ != null);
            Debug.Assert(attacks_ != null);

        }
        public IList<IAttack> GetAttackList()
        {
            return attacks_;
        }

        public ElementType GetElementType()
        {
            return element_type_;
        }

        public int GetLevel()
        {
            return level_;
        }

        public string GetName()
        {
            return name_;
        }

        public void SetAttackList(IList<IAttack> attacks)
        {
            ValidateAttacks(attacks);
            attacks_ = attacks.AsReadOnly();
        }

        protected void ValidateAttacks(IList<IAttack> attacks)  // non-interface (i.e. non-virtual.
        {
            if (attacks == null) throw (new ArgumentNullException(nameof(attacks)));
            if (attacks.Count < 1) throw new ArgumentOutOfRangeException(nameof(attacks));  // Attack() requirement.
        }

        public void SetElementType(ElementType elementType)
        {
            element_type_ = elementType;
        }

        public void SetLevel(int level)
        {
            ValidateLevel(level);
            level_ = level;
        }

        public void ValidateLevel(int level)
        {
            if (level < 1) throw new ArgumentOutOfRangeException(nameof(level));
        }
        public void SetName(string name)
        {
            ValidateName(name);
            name_ = name;
        }
        protected void ValidateName(string name)
        {
            if (name == null) throw (new ArgumentNullException(nameof(name)));
            if (name.Length < 2 || name.Length > 15) throw new ArgumentOutOfRangeException(nameof(name));
        }


    }
}
