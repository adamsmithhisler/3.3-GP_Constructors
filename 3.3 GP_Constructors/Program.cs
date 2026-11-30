
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 GP - Constructors
 *
 * Main application demonstrating constructor overloading,
 * constructor chaining, input validation, and default
 * constructors through Date1 and Date2 objects.
 *******************************************************************/

using System;

public class ConstructorDemo
{
    public static void Main(string[] args)
    {
        Console.WriteLine(
            "\nAdam Smithhisler, Week 3 Constructors GP\n");

        // Date1: Valid information.
        Date1 date1 = new Date1(11, "Monday", 9);

        Console.WriteLine(
            "Date 1 created with valid information:\n" + date1);

        // Date1: Invalid day.
        date1 = new Date1(42, "Monday", 9);

        Console.WriteLine(
            "Date 1 created with invalid day:\n" + date1);

        // Date1: Invalid day name.
        date1 = new Date1(12, "Friesday", 9);

        Console.WriteLine(
            "Date 1 created with invalid day name:\n" + date1);

        // Date1: Invalid month.
        date1 = new Date1(12, "Monday", 13);

        Console.WriteLine(
            "Date 1 created with invalid month:\n" + date1);

        // Date1: No-argument constructor.
        date1 = new Date1();

        Console.WriteLine(
            "Date 1 created with no-arg constructor:\n" + date1);

        // Date1: Two-parameter constructor.
        date1 = new Date1(13, "Friday");

        Console.WriteLine(
            "Date 1 created with 2-param constructor:\n" + date1);

        // Date1: One-parameter constructor.
        date1 = new Date1(6);

        Console.WriteLine(
            "Date 1 created with 1-param constructor:\n" + date1);

        // Date2: Compiler-provided default constructor.
        Date2 date2 = new Date2();

        Console.WriteLine(
            "Date 2 created with default constructor:\n" + date2);

        // Date2: Valid date.
        date2.SetDate2("07/04/1776");

        Console.WriteLine(
            "Date 2 updated with a valid date:\n" + date2);

        // Date2: Invalid date.
        date2.SetDate2("Independence Day");

        Console.WriteLine(
            "Date 2 updated with an invalid date:\n" + date2);
    }
}
