#!/usr/bin/env dotnet
#:include "../Helpers/TestHelper.cs"

using Helpers;

const string filePath = "./data.txt";
const string testFileAPath = "./testDataA.txt";
const string testFileBPath = "./testDataB.txt";
const string testFileCPath = "./testDataC.txt";
const string testFileDPath = "./testDataD.txt";
const string testFileEPath = "./testDataE.txt";
const string testFileFPath = "./testDataF.txt";

List<char> waypoints =
[
    'r', 'o', 'y',
    'g', 'b', 'v'
];

List<char> waypoints2 =
[
    'r', 'v', 'b',
    'g', 'y', 'o'
];

// PART I
TestHelper.AssertEqual(11, SolvePartI(testFileAPath));
TestHelper.AssertEqual(30, SolvePartI(testFileBPath));
TestHelper.AssertEqual(35, SolvePartI(testFileCPath));
Console.WriteLine($"Result: {SolvePartI(filePath)}"); // 3963

// PART II
TestHelper.AssertEqual(33, SolvePartII(testFileDPath));
TestHelper.AssertEqual(55, SolvePartII(testFileEPath));
TestHelper.AssertEqual(103, SolvePartII(testFileFPath));
Console.WriteLine($"Result: {SolvePartII(filePath)}"); // 6427

return;

int SolvePartI(string inputFilePath)
{
    var travelDistance = 0;
    var program = File.ReadAllText(inputFilePath);

    var lastStep = 'r';
    foreach (var step in program)
    {
        var idxLastStep = waypoints.IndexOf(lastStep);
        var idxStep = waypoints.IndexOf(step);
        
        travelDistance += (idxStep - idxLastStep + waypoints.Count -1) % waypoints.Count + 1;

        lastStep = step;
    }
    
    return travelDistance;
}

int SolvePartII(string inputFilePath)
{
    var travelDistance = 0;
    var program = File.ReadAllText(inputFilePath).ToCharArray();

    var lastStep = 'r';
    foreach (var step in waypoints2)
    {
        var count = program.Count(x => x == step);
        
        if(count == 0)
        {
            continue;
        }
        
        var idxLastStep = waypoints.IndexOf(lastStep);
        var idxStep = waypoints.IndexOf(step);
       
        var distanceFromLastStep = (idxStep - idxLastStep + waypoints.Count -1) % waypoints.Count + 1;
        travelDistance += distanceFromLastStep + waypoints.Count * (count -1);
        
        lastStep = step;
    }
    
    return travelDistance;
}