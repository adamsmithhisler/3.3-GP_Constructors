
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 GP - Constructors
 *
 * Demonstrates constructor overloading using three parameterized
 * constructors and one no-argument constructor.
 *
 * The main constructor validates the date information.
 * The remaining constructors call the main constructor using
 * the "this" keyword and supply default values where needed.
 *******************************************************************/

using System;
using System.Collections.Generic;

public class Date1
{
    public int Day { get; private set; }
    public string DayName { get; private set; }
    public int Month { get; private set; }
    public string Datestring { get; private set; }

    private readonly List<string> ValidDays = new List<string>
    {
        "Sunday",
        "Monday",
        "Tuesday",
        "Wednesday",
        "Thursday",
        "Friday",
        "Saturday"
    };

    // Main parameterized constructor.
    public Date1(int day, string dayName, int month)
    {
        if (day < 1 || day > 31)
        {
            Datestring =
                "Invalid Day specified - must be in range 1 - 31\n";

            DayName = string.Empty;
        }
        else if (!ValidDays.Contains(dayName))
        {
            Datestring = "Invalid Day Name specified\n";
            DayName = string.Empty;
        }
        else if (month < 1 || month > 12)
        {
            Datestring =
                "Invalid Month specified - must be in range 1 - 12\n";

            DayName = string.Empty;
        }
        else
        {
            Day = day;
            DayName = dayName;
            Month = month;

            Datestring = GenerateDatestring();
        }
    }

    // No-argument constructor.
    public Date1() : this(1, "Sunday", 1)
    {
    }

    // Two-parameter constructor.
    public Date1(int day, string dayName)
        : this(day, dayName, 1)
    {
    }

    // One-parameter constructor.
    public Date1(int month)
        : this(1, "Sunday", month)
    {
    }

    private string GenerateDatestring()
    {
        return string.Format(
            "Date string Created:\n{0}{1}\n{2}{3}\n{4}{5}\n",
            "     Day: ", Day,
            "     Day Name: ", DayName,
            "     Month: ", Month);
    }

    public override string ToString()
    {
        return Datestring;
    }
}
