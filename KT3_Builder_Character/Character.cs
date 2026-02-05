public class Character
{
    public string Class { get; set; }
    public string Weapon { get; set; }
    public string Armor { get; set; }
    public int Level { get; set; }

    public bool HasMagic { get; set; }
    public bool HasPet { get; set; }

    public override string ToString()
    {
        return $"Character:\n" +
               $"- Class: {Class}\n" +
               $"- Weapon: {Weapon}\n" +
               $"- Armor: {Armor}\n" +
               $"- Level: {Level}\n" +
               $"- Magic: {(HasMagic ? "Yes" : "No")}\n" +
               $"- Pet: {(HasPet ? "Yes" : "No")}";
    }
}
