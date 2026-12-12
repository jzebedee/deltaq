using DeltaQ.SuffixSorting;
using DeltaQ.SuffixSorting.LibDivSufSort;
using DeltaQ.SuffixSorting.SAIS;
using Humanizer;
using System;
using System.CommandLine;
using System.Diagnostics;
using System.IO;

namespace DeltaQ.CommandLine;
using static Defaults;

internal static partial class Commands
{
    public static Command BsDiffCommand()
    {
        var oldFileArg = new Argument<string>("oldfile") { Description = "Original file (input)" };
        var newFileArg = new Argument<string>("newfile") { Description = "New file (input)" };
        var deltaFileArg = new Argument<string>("deltafile") { Description = "Delta file (output)" };
        var algoOpt = new Option<string>("--suffix-sort", "-ss")
        {
            Description = "Suffix sort library: [sais], [divsufsort]",
            HelpName = "LIB",
        };
        algoOpt.AcceptOnlyFromAmong("sais", "divsufsort");

        var command = new Command("bsdiff", "Generate a BSDIFF-compatible delta (difference) between two files")
        {
            oldFileArg,
            newFileArg,
            deltaFileArg,
            algoOpt,
        };

        command.SetAction(parseResult =>
        {
            var oldFile = parseResult.GetRequiredValue(oldFileArg);
            var newFile = parseResult.GetRequiredValue(newFileArg);
            var deltaFile = parseResult.GetRequiredValue(deltaFileArg);
            var algo = parseResult.GetValue(algoOpt);
            ISuffixSort sort = algo switch
            {
                "sais" => new SAIS(),
                "divsufsort" => new LibDivSufSort(),
                _ => GetDefaultSort()
            };
            Console.WriteLine("Generating BsDiff delta between");
            Console.WriteLine($@"Old file: ""{oldFile}""");
            Console.WriteLine($@"New file: ""{newFile}""");
            if (algo is not null)
            {
                Console.WriteLine($"with suffix sort {sort.GetType().Name}");
            }
            Console.WriteLine();
            try
            {
                Stopwatch sw;
                {
                    var oldBytes = File.ReadAllBytes(oldFile);
                    var newBytes = File.ReadAllBytes(newFile);
                    using var fsDelta = File.Create(deltaFile);
                    sw = Stopwatch.StartNew();
                    BsDiff.Diff.Create(oldBytes, newBytes, fsDelta, sort);
                    sw.Stop();
                }

                Console.WriteLine($"Finished in {sw.Elapsed.Humanize()} [{sw.Elapsed}]");
                Console.WriteLine($@"Delta file: ""{deltaFile}""");
                var deltaFileInfo = new FileInfo(deltaFile);
                var deltaFileRatio = (double)deltaFileInfo.Length / (new FileInfo(oldFile).Length + new FileInfo(newFile).Length);
                Console.WriteLine($@"Delta size: {deltaFileInfo.Length.Bytes()} ({deltaFileRatio:0.00%})");
            }
            catch
            {
                Console.Error.WriteLine("Failed to create delta");
                throw;
            }
            return 0;
        });

        return command;
    }
}