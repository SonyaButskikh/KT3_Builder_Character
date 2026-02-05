public class WarriorBuilder : ICharacterBuilder
{
    private Character _character = new Character();

    public void SetClass()
    {
        _character.Class = "Warrior";
    }

    public void SetWeapon()
    {
        _character.Weapon = "Sword";
    }

    public void SetArmor()
    {
        _character.Armor = "Heavy Armor";
    }

    public void SetLevel(int level)
    {
        _character.Level = level;
    }

    public void AddMagic()
    {
        _character.HasMagic = false;
    }

    public void AddPet()
    {
        _character.HasPet = true;
    }

    public Character GetResult()
    {
        return _character;
    }
}
