public class MageBuilder : ICharacterBuilder
{
    private Character _character = new Character();

    public void SetClass()
    {
        _character.Class = "Mage";
    }

    public void SetWeapon()
    {
        _character.Weapon = "Staff";
    }

    public void SetArmor()
    {
        _character.Armor = "Robe";
    }

    public void SetLevel(int level)
    {
        _character.Level = level;
    }

    public void AddMagic()
    {
        _character.HasMagic = true;
    }

    public void AddPet()
    {
        _character.HasPet = false;
    }

    public Character GetResult()
    {
        return _character;
    }
}
