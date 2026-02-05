public interface ICharacterBuilder
{
    void SetClass();
    void SetWeapon();
    void SetArmor();
    void SetLevel(int level);

    void AddMagic();
    void AddPet();

    Character GetResult();
}
