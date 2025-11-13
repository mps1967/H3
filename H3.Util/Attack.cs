using H3.Abstract;

namespace H3.Util
{
    public class Attack:IAttack
    {
        public Attack(string name, ElementType type, int base_power)
        {
            Name = name;
            Type = type;
            ArgumentOutOfRangeException.ThrowIfNegative(base_power);
            BasePower = base_power;
        }
        public String Name { get; private set; }
         public ElementType Type { get; private set; }
         public int BasePower { get; private set; }

        public void Use(int level)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(level);
            int power = BasePower + level;
            string type = Type.ToString();
            Console.WriteLine($"{Name}({type}) hit with a power of {power}");
        }

        public string MenuEntry(int num, int level)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(level);
            int power = BasePower + level;
            ArgumentOutOfRangeException.ThrowIfLessThan(num, 1);
            string type = Type.ToString();
            return $"{num}. {Name}_{type}_{power}";
        }
    }
}
