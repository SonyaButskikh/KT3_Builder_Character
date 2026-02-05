public class CharacterDirector
{
    public Character BuildBasicCharacter(ICharacterBuilder builder)
    {
        builder.SetClass();
        builder.SetWeapon();
        builder.SetArmor();
        builder.SetLevel(1);
        return builder.GetResult();
    }

    public Character BuildAdvancedCharacter(ICharacterBuilder builder)
    {
        builder.SetClass();
        builder.SetWeapon();
        builder.SetArmor();
        builder.SetLevel(10);
        builder.AddMagic();
        builder.AddPet();
        return builder.GetResult();
    }
}
