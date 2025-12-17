using System;
using System.Collections.Generic;

public class DictionaryConversion
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- Python Dictionary Conversion in C# ---");

        // The Python dictionary is: {1: "A", 2: 54, 3: False}
        // Keys: All int (1, 2, 3)
        // Values: Mixed types (string, int, bool)

        // =================================================================
        // Method 1: Using <int, object> (The most direct conversion)
        // =================================================================
        // The 'object' type is the base type for all C# types, allowing it to hold 
        // a string, int, bool, or any other value. This matches the mixed-type nature
        // of the Python dictionary's values.

        Dictionary<int, object> mixedValueDict = new Dictionary<int, object>
        {
            { 1, "A" },    // string
            { 2, 54 },     // int
            { 3, false }   // bool
        };

        Console.WriteLine("\nMethod 1: Dictionary<int, object>");
        Console.WriteLine("----------------------------------");

        // When retrieving values, you often need to explicitly cast them back 
        // to their specific type if you want to use type-specific operations.

        string valueOne = (string)mixedValueDict[1];
        int valueTwo = (int)mixedValueDict[2];
        bool valueThree = (bool)mixedValueDict[3];

        Console.WriteLine($"Key 1 (string): {valueOne} (Type: {valueOne.GetType().Name})");
        Console.WriteLine($"Key 2 (int): {valueTwo} (Type: {valueTwo.GetType().Name})");
        Console.WriteLine($"Key 3 (bool): {valueThree} (Type: {valueThree.GetType().Name})");

        // Example of type-specific operation (only possible after casting):
        Console.WriteLine($"Key 2 * 2 = {valueTwo * 2}"); 


        // =================================================================
        // Method 2: Defining a Custom Class/Struct (The "C#-friendly" way)
        // =================================================================
        // In strongly typed languages, if your keys always represent fixed properties, 
        // it is often better practice to use a custom class/struct instead of a dictionary 
        // with mixed 'object' types. This avoids runtime casting errors.

        Console.WriteLine("\nMethod 2: Custom Class/Struct (C# Best Practice)");
        Console.WriteLine("-------------------------------------------------");
        
        // Since the keys (1, 2, 3) seem to be acting like fixed field IDs, 
        // we can define a struct that holds these values explicitly.
        
        var record = new MixedRecord
        {
            FieldID_1 = "A",
            FieldID_2 = 54,
            FieldID_3 = false
        };

        Console.WriteLine($"Field 1 (string): {record.FieldID_1}");
        Console.WriteLine($"Field 2 (int): {record.FieldID_2}");
        Console.WriteLine($"Field 3 (bool): {record.FieldID_3}");
        
        // No casting is necessary here, and all types are known at compile time.
        Console.WriteLine($"Field 2 * 2 = {record.FieldID_2 * 2}");
    }
}

// Custom structure matching the fixed keys and values
public struct MixedRecord
{
    public string FieldID_1 { get; set; }
    public int FieldID_2 { get; set; }
    public bool FieldID_3 { get; set; }
}
