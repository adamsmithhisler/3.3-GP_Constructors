
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 GP - Constructors
 *
 * Demonstrates using a compiler-provided default constructor.
 *
 * No constructor is explicitly declared.
 * The SetDate2 method assigns and validates date information.
 * ToString provides formatted output.
 *******************************************************************/

using System;

public class Date2
{
    private string Datestring = "No date specified";
    private DateTime StoredDate = new DateTime();

    public void SetDate2(string datestring)
    {
        // Check whether the supplied value is a valid date.
        if (DateTime.TryParse(datestring, out StoredDate))
        {
            Datestring = datestring;
        }
        else
        {
            Datestring =
                "Invalid date format. Value specified was: "
                + datestring;

            StoredDate = new DateTime();
        }
    }

    public override string ToString()
    {
        return string.Format(
            "Date string Value: {0}\nStored Date Value: {1}\n",
            Datestring,
            StoredDate.ToString());
    }
}
