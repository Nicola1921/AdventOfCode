#!/usr/bin/env dotnet
#:include "../Helpers/TestHelper.cs"

using Helpers;

const string filePath = "./data.txt";
const string testFilePath = "./testData.txt";

// PART I
TestHelper.AssertEqual(186276, Solve(testFilePath));
Console.WriteLine($"Result: {Solve(filePath)}"); // 30132480

// PART II
TestHelper.AssertEqual(193050, Solve(testFilePath, false));
Console.WriteLine($"Result: {Solve(filePath, false)}"); // 13971330

return;

static int Solve(string inputFilePath, bool desc = true)
{
    var numbers = File.ReadAllLines(inputFilePath).Select(int.Parse);

    var numbersCounted = numbers
        .GroupBy(num => num)
        .Select(group => new { Number = group.Key, Count = group.Count() })
        .OrderBy(x => desc ? -x.Count : x.Count)
        .Take(3)
        .ToList();

    return numbersCounted[0].Number * numbersCounted[1].Number * numbersCounted[2].Number;
}
