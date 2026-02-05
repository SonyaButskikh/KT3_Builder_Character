using System;

class Program
{
    static void Main()
    {
        CharacterDirector director = new CharacterDirector();

        // Базовый воин
        ICharacterBuilder warriorBuilder = new WarriorBuilder();
        Character warrior = director.BuildBasicCharacter(warriorBuilder);
        Console.WriteLine("Basic Warrior:\n" + warrior);
        Console.WriteLine();

        // Продвинутый маг
        ICharacterBuilder mageBuilder = new MageBuilder();
        Character mage = director.BuildAdvancedCharacter(mageBuilder);
        Console.WriteLine("Advanced Mage:\n" + mage);
        Console.WriteLine();

        // Кастомный персонаж (без директора)
        ICharacterBuilder customBuilder = new MageBuilder();
        customBuilder.SetClass();
        customBuilder.SetWeapon();
        customBuilder.SetArmor();
        customBuilder.SetLevel(5);
        customBuilder.AddMagic();

        Character customCharacter = customBuilder.GetResult();
        Console.WriteLine("Custom Character:\n" + customCharacter);

        Console.ReadKey();
    }
}
