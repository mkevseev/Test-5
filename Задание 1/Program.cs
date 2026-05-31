using System;
using System.Collections.Generic;
using System.Linq;


string[] names = ["Иванов Иван Иванович", "Петров Петр Петрович", "Юлина Юлия Юлиановна", "Сидоров Сидор Сидорович", "Павлов Павел Павлович", "Георгиев Георг Георгиевич"];
AutomaticVacation(names);

static void AutomaticVacation(string[] names)
{
    if (names.Length == 0)
        return;

    var VacationDictionary = new Dictionary<string, List<DateTime>>();

    foreach (var name in names)
        VacationDictionary.Add(name, new List<DateTime>());


    var AviableWorkingDaysOfWeekWithoutWeekends = new List<string>() { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };
    // Список отпусков сотрудников
    List<DateTime> Vacations = new List<DateTime>();
    List<DateTime> dateList = new List<DateTime>();
    List<DateTime> SetDateList = new List<DateTime>();
    foreach (var VacationList in VacationDictionary)
    {
        Random gen = new Random();
        Random step = new Random();
        DateTime start = new DateTime(DateTime.Now.Year, 1, 1);
        DateTime end = new DateTime(DateTime.Today.Year, 12, 31);
        dateList = VacationList.Value;
        int vacationCount = 28;
        while (vacationCount > 0)
        {
            int range = (end - start).Days;
            var startDate = start.AddDays(gen.Next(range));

            if (AviableWorkingDaysOfWeekWithoutWeekends.Contains(startDate.DayOfWeek.ToString()))
            {
                string[] vacationSteps = { "7", "14" };
                int vacIndex = gen.Next(vacationSteps.Length);
                var endDate = new DateTime(DateTime.Now.Year, 12, 31);
                int difference = 0;
                if (vacationSteps[vacIndex] == "7")
                {
                    endDate = startDate.AddDays(7);
                    difference = 7;
                }
                if (vacationSteps[vacIndex] == "14")
                {
                    endDate = startDate.AddDays(14);
                    difference = 14;
                }

                if (vacationCount <= 7)
                {
                    endDate = startDate.AddDays(7);
                    difference = 7;
                }

                // Проверка условий по отпуску
                bool CanCreateVacation = false;
                bool existStart = false;
                bool existEnd = false;
                if (!Vacations.Any(element => element >= startDate && element <= endDate))
                {
                    if (!Vacations.Any(element => element.AddDays(3) >= startDate && element.AddDays(3) <= endDate))
                    {
                        existStart = dateList.Any(element => element.AddMonths(1) >= startDate && element.AddMonths(1) >= endDate);
                        existEnd = dateList.Any(element => element.AddMonths(-1) <= startDate && element.AddMonths(-1) <= endDate);
                        if (!existStart || !existEnd)
                            CanCreateVacation = true;
                    }
                }

                if (CanCreateVacation)
                {
                    for (DateTime dt = startDate; dt < endDate; dt = dt.AddDays(1))
                    {
                        Vacations.Add(dt);
                        dateList.Add(dt);
                    }
                    vacationCount -= difference;
                }
            }
        }
    }
    foreach (var VacationList in VacationDictionary)
    {
        SetDateList = VacationList.Value;
        Console.WriteLine("Дни отпуска " + VacationList.Key + " : ");
        for (int i = 0; i < SetDateList.Count; i++) { Console.WriteLine(SetDateList[i].ToString("dd.MM.yyyy")); }
    }
    Console.ReadKey();
}
