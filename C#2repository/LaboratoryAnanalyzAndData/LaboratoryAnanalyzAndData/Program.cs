using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;


(string[] Expected, string[] Scanned)[] examples =
[
    (["A", "B", "C"], ["B", "B", "D", "A", "D"]),
    (["A", "B"], ["B", "A"]),
    ([], ["X", "X", "X"]),
    (["A", "B"], []),
    ([], []),
];

foreach (var example in examples)
{
    DeliveryReport report = CheckDelivery(example.Expected, example.Scanned);
    Console.WriteLine($"Бракує: [{string.Join(", ", report.Missing)}]; " +
                      $"зайві: [{string.Join(", ", report.Unexpected)}]; " +
                      $"повтори: [{string.Join(", ", report.Repeated)}]");
}

static DeliveryReport CheckDelivery(string[] expected, string[] scanned)
{

    HashSet<string> expectedSet = new(expected);
    HashSet<string> alreadyScanned = new();
    HashSet<string> repeatedSet = new();
    HashSet<string> unexpectedSet = new();

    List<string> unexpected = new();
    List<string> repeated = new();
    List<string> missing = new();

    foreach (string id in scanned)
    {
        if (alreadyScanned.Contains(id))
        {
            if (!repeatedSet.Contains(id))
            {
                repeated.Add(id);
                repeatedSet.Add(id);
            }
        }
        else
        {
            alreadyScanned.Add(id);
        }

        if (!expectedSet.Contains(id) && !unexpectedSet.Contains(id))
        {
            unexpected.Add(id);
            unexpectedSet.Add(id);
        }


    }
    foreach (string id in expected)
    {
        if (!alreadyScanned.Contains(id))
        {
            missing.Add(id);
        }
    }

    throw new NotImplementedException();
}

public sealed record DeliveryReport(
    List<string> Missing, List<string> Unexpected, List<string> Repeated);