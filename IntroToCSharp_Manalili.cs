using System;

namespace CodacLogisticsFuelAuditor
{
    class Program
    {
        static void Main(string[] args)
        {
            /* HEADER COMMENT
             * Program: Codac Logistics Delivery & Fuel Auditor
             * Purpose: Track daily fuel expenses and delivery performance over 5-day work week
             * Author: Nicole Manalili
             * Date: [Current Date]
             * Concepts Demonstrated: Data types, loops, arrays, validation, control flow
             */
            
            Console.WriteLine("=== Codac Logistics Delivery & Fuel Auditor ===\n");
            
            // ============================================
            // TASK 1: DRIVER PROFILE & DISTANCE VALIDATION
            // ============================================
            
            // Using string for text data - stores sequence of characters for names
            Console.Write("Enter Driver's Full Name: ");
            string driverName = Console.ReadLine();
            
            // Using decimal for financial data - precise decimal representation, no rounding errors
            Console.Write("Enter Weekly Fuel Budget (in currency): ");
            decimal weeklyBudget = decimal.Parse(Console.ReadLine());
            
            // Using double for distance - handles decimal values for measurements
            double totalDistance = 0;
            
            /* VALIDATION USING WHILE LOOP
             * Why while is better than if for distance validation:
             * 1. While loop repeats until valid input is received
             * 2. If statement would check only once, requiring goto or complex logic
             * 3. While provides clean input validation with retry capability
             */
            bool isValidDistance = false;
            while (!isValidDistance)
            {
                Console.Write("Enter Total Distance Traveled this week (1.0 to 5000.0 km): ");
                string input = Console.ReadLine();
                
                // Try to parse the input
                if (double.TryParse(input, out totalDistance))
                {
                    if (totalDistance >= 1.0 && totalDistance <= 5000.0)
                    {
                        isValidDistance = true;
                    }
                    else
                    {
                        Console.WriteLine("ERROR: Distance must be between 1.0 and 5000.0 km. Please try again.\n");
                    }
                }
                else
                {
                    Console.WriteLine("ERROR: Please enter a valid number.\n");
                }
            }
            
            // ============================================
            // TASK 2: FUEL EXPENSE TRACKING (5-DAY ARRAY)
            // ============================================
            
            // Using decimal array - stores 5 daily fuel expenses with financial precision
            decimal[] fuelExpenses = new decimal[5];
            decimal totalFuelSpent = 0;
            
            Console.WriteLine("\n=== Daily Fuel Expense Entry ===");
            
            /* FOR LOOP WITH (i + 1) EXPLANATION:
             * Arrays are 0-indexed: fuelExpenses[0], fuelExpenses[1], etc.
             * But days are 1-indexed: Day 1, Day 2, etc.
             * (i + 1) converts array index to human-readable day number
             */
            for (int i = 0; i < fuelExpenses.Length; i++)
            {
                bool isValidExpense = false;
                while (!isValidExpense)
                {
                    Console.Write($"Enter fuel cost for Day {i + 1}: ");
                    string expenseInput = Console.ReadLine();
                    
                    if (decimal.TryParse(expenseInput, out decimal dailyExpense))
                    {
                        if (dailyExpense >= 0)
                        {
                            fuelExpenses[i] = dailyExpense;
                            totalFuelSpent += dailyExpense;
                            isValidExpense = true;
                        }
                        else
                        {
                            Console.WriteLine("ERROR: Expense cannot be negative. Please try again.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("ERROR: Please enter a valid amount.");
                    }
                }
            }
            
            // ============================================
            // TASK 3: PERFORMANCE ANALYSIS
            // ============================================
            
            // Calculate average daily expense
            decimal averageDailyExpense = totalFuelSpent / 5;
            
            // Calculate fuel efficiency (km per currency unit)
            double fuelEfficiency = 0;
            if (totalFuelSpent > 0)
            {
                fuelEfficiency = totalDistance / (double)totalFuelSpent;
            }
            
            // Determine efficiency rating
            string efficiencyRating;
            if (fuelEfficiency > 15)
            {
                efficiencyRating = "High Efficiency";
            }
            else if (fuelEfficiency >= 10)
            {
                efficiencyRating = "Standard Efficiency";
            }
            else
            {
                efficiencyRating = "Low Efficiency / Maintenance Required";
            }
            
            // Determine budget status using bool type
            bool isUnderBudget = totalFuelSpent <= weeklyBudget;
            
            // ============================================
            // TASK 4: THE AUDIT REPORT
            // ============================================
            
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("CODAC LOGISTICS - FUEL AUDIT REPORT");
            Console.WriteLine(new string('=', 60));
            
            // Driver Information
            Console.WriteLine($"\nDRIVER PROFILE");
            Console.WriteLine($"Name: {driverName}");
            Console.WriteLine($"Weekly Budget: {weeklyBudget:C}");
            Console.WriteLine($"Distance Traveled: {totalDistance:F2} km");
            
            // Expense Breakdown
            Console.WriteLine($"\n5-DAY EXPENSE BREAKDOWN");
            for (int i = 0; i < fuelExpenses.Length; i++)
            {
                Console.WriteLine($"  Day {i + 1}: {fuelExpenses[i]:C}");
            }
            
            // Financial Summary
            Console.WriteLine($"\nFINANCIAL SUMMARY");
            Console.WriteLine($"Total Fuel Spent: {totalFuelSpent:C}");
            Console.WriteLine($"Average Daily Expense: {averageDailyExpense:C}");
            Console.WriteLine($"Budget Status: {(isUnderBudget ? "UNDER BUDGET ✓" : "OVER BUDGET ✗")}");
            Console.WriteLine($"Budget Difference: {Math.Abs(weeklyBudget - totalFuelSpent):C} {(isUnderBudget ? "saved" : "overspent")}");
            
            // Performance Analysis
            Console.WriteLine($"\nPERFORMANCE ANALYSIS");
            Console.WriteLine($"Fuel Efficiency: {fuelEfficiency:F2} km per currency unit");
            Console.WriteLine($"Efficiency Rating: {efficiencyRating}");
            
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("AUDIT COMPLETE");
            Console.WriteLine(new string('=', 60));
            
            // Keep console open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}