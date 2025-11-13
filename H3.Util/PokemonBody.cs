using H3.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Emit;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace H3.Util
{
    internal class PokemonBody : IPokemonBody
    {
        public static string whoami(IPokemonBody body)
        {
            return $"{body.GetName()}({body.GetLevel()})";

        }
        // access to members through the interface methods, not properties.
        private string name_;
        private int level_;
        private ElementType element_type_;
        private IList<IAttack> attacks_;
        // overrides the class hierarchy.
        // Charmaleon must no longer evolve even though it derives from Charmander.
        // one-way setting.
        // we will not be able to have something that evolves deriving from Charmaleon without
        // a redesign.
        // I think that's OK because if it derives from Charmaleon it also derives from Charmander so
        // with a cast it could also evolve to a Charmaleon, which feels like nonsense.
        // So we institute this one-way setting checked behavior.evolve time.
        protected bool can_evolve_ = true;
        public PokemonBody(string name, int level, ElementType element_type, IList<IAttack> attacks)
        {
            name_ = name;
            level_ = level;
            element_type_ = element_type;
            attacks_ = attacks.AsReadOnly();
            BaseValidate();
        }
        // Cannot call the interface method in constructor.
        // in Microsoft's C#, unlike in a solid language like C++,
        // calling an interface method in constructor calls the method of the
        // method of the actual derived class being constructed despite the
        // fact that the derived class is not yet fully constructed when its
        // base is being constructed.
        // This cannot be intentional because when the base class is being 
        // written, all its derivations cannot and should not be known or
        // constrained in their implementation.
        // The function is offered (protected) to derived classes.
        protected void BaseValidate()
        {
            ArgumentNullException.ThrowIfNull(name_);
            ArgumentOutOfRangeException.ThrowIfLessThan(
                name_.Length, 
                Constants.MinNameLength);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(
                name_.Length, 
                Constants.MaxNameLength);
            ArgumentOutOfRangeException.ThrowIfLessThan(
                level_, 
                Constants.MinLevel);
            ArgumentNullException.ThrowIfNull(attacks_);
            ArgumentOutOfRangeException.ThrowIfLessThan(
                attacks_.Count, 
                Constants.MinAttacks);
                // Attack() requirement.
        }

        protected PokemonBody BaseClone()
        {
            return new PokemonBody(name_, level_, element_type_, attacks_);
        }
        public IPokemonBody ChangeElementType(ElementType type)
        {
            PokemonBody pb = BaseClone();
            pb.element_type_ = type;
            pb.BaseValidate();
            return pb;
        }

        public IPokemonBody ChangeLevel(int level)
        {
            PokemonBody pb = BaseClone();
            pb.level_ = level;
            pb.BaseValidate();
            return pb;
        }

        public IPokemonBody ChangeName(string name)
        {
            PokemonBody pb = BaseClone();
            pb.name_ = name;
            pb.BaseValidate();
            return pb;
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

        public bool CanEvolve() { return can_evolve_; }
    }
}
    