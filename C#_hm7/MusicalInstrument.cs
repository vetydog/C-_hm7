
using System;

public class MusicalInstrument
{
    protected string Name;
    protected string Description;
    protected string HistoryText;
    protected string SoundText;

    public MusicalInstrument(string name, string description, string history, string sound)
    {
        Name = name;
        Description = description;
        HistoryText = history;
        SoundText = sound;
    }

    public virtual void Sound()
    {
        Console.WriteLine(SoundText);
    }

    public virtual void Show()
    {
        Console.WriteLine($"Інструмент: {Name}");
    }

    public virtual void Desc()
    {
        Console.WriteLine($"Опис: {Description}");
    }

    public virtual void History()
    {
        Console.WriteLine($"Історія: {HistoryText}");
    }
}
