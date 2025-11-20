namespace DuelingSystem
{
    public enum SpellEffect
    {
        Damage,
        Stunning,
        Disarming
    }

    public class Spell
    {
        public string Name { get; }
        public int Damage { get; }
        public SpellEffect Effect { get; }

        public Spell(string name, int damage, SpellEffect effect)
        {
            Name = name;
            Damage = damage;
            Effect = effect;
        }
    }
}