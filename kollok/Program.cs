using System;
using System.Collections.Generic;
using System.Linq;

public enum WeekDay
{
    Понедельник = 1,
    Вторник = 2,
    Среда = 3,
    Четверг = 4,
    Пятница = 5,
    Суббота = 6
}

public class Lesson : IComparable<Lesson>
{
    private static char currentLetter = 'A';
    private static Random random = new Random();
    private static List<Lesson> generatedLessons = new List<Lesson>();

    public string Label { get; set; }
    public int Number { get; set; }
    public int WeekNumber { get; set; }
    public WeekDay DayOfWeek { get; set; }
    public string GroupNumber { get; set; }

    public Lesson()
    {
        do
        {
            Label = currentLetter.ToString();
            Number = random.Next(1, 7);
            WeekNumber = random.Next(0, 3);
            DayOfWeek = (WeekDay)random.Next(1, 7);
            GroupNumber = random.Next(11, 14).ToString();

            currentLetter = currentLetter == 'Z' ? 'A' : (char)(currentLetter + 1);

        } while (IsDuplicateLesson());

        generatedLessons.Add(this);
    }

    private bool IsDuplicateLesson()
    {
        return generatedLessons.Any(lesson =>
            lesson.Number == this.Number &&
            lesson.WeekNumber == this.WeekNumber &&
            lesson.DayOfWeek == this.DayOfWeek &&
            lesson.GroupNumber == this.GroupNumber);
    }

    public Lesson(string label, int number, int weekNumber, WeekDay dayOfWeek, string groupNumber)
    {
        Label = label;
        Number = number;
        WeekNumber = weekNumber;
        DayOfWeek = dayOfWeek;
        GroupNumber = groupNumber;

        generatedLessons.Add(this);
    }

    public int CompareTo(Lesson other)
    {
        if (other == null) return 1;

        int groupComparison = string.Compare(this.GroupNumber, other.GroupNumber, StringComparison.Ordinal);
        if (groupComparison != 0)
            return groupComparison;

        int dayComparison = this.DayOfWeek.CompareTo(other.DayOfWeek);
        if (dayComparison != 0)
            return dayComparison;

        int numberComparison = this.Number.CompareTo(other.Number);
        if (numberComparison != 0)
            return numberComparison;

        return this.WeekNumber.CompareTo(other.WeekNumber);
    }

    public override string ToString()
    {
        string weekInfo;
        switch (WeekNumber)
        {
            case 0:
                weekInfo = "каждую неделю";
                break;
            case 1:
                weekInfo = "первая неделя";
                break;
            case 2:
                weekInfo = "вторая неделя";
                break;
            default:
                weekInfo = "неизвестно";
                break;
        }

        return $"{Label}, {Number} пара {DayOfWeek.ToString().ToLower()}, {GroupNumber} группа, {weekInfo}";
    }
}

public class Schedule
{
    public string Name { get; set; }
    public List<Lesson> Lessons { get; set; }

    public Schedule(string name)
    {
        Name = name;
        Lessons = new List<Lesson>();
    }

    public void Add(Lesson lesson)
    {
        Lessons.Add(lesson);
    }

    public void Add(string label, int number, int weekNumber, WeekDay dayOfWeek, string groupNumber)
    {
        Lessons.Add(new Lesson(label, number, weekNumber, dayOfWeek, groupNumber));
    }

    public void Sort()
    {
        Lessons.Sort();
    }

    public override string ToString()
    {
        if (Lessons.Count == 0)
            return $"Расписание факультета '{Name}' пустое";

        string result = "";

        for (int i = 0; i < Lessons.Count; i++)
        {
            result += $"{i + 1}. {Lessons[i].ToString()}\n";
        }

        return result;
    }
}

class Program
{
    static void Main()
    {
        Lesson les1 = new Lesson();
        Lesson les2 = new Lesson();
        Lesson les3 = new Lesson();

        Lesson lesMat = new Lesson("Матан", 1, 0, WeekDay.Понедельник, "11");
        Lesson lesAlg = new Lesson("Алгебра", 2, 1, WeekDay.Понедельник, "11");
        Lesson lesAlgPract = new Lesson("Алгебра", 2, 1, WeekDay.Понедельник, "21");

        Schedule schedule = new Schedule("ФМиКН");
        schedule.Add(les3);
        schedule.Add(les2);
        schedule.Add(les1);
        schedule.Add(lesAlg);
        schedule.Add(lesAlgPract);
        schedule.Add(lesMat);

        Console.WriteLine("До сортировки:");
        Console.WriteLine(schedule);

        schedule.Sort();

        Console.WriteLine("После сортировки:");
        Console.WriteLine(schedule);
    }
}