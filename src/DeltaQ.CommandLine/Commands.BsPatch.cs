using Humanizer;
using System;
using System.CommandLine;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;

namespace DeltaQ.CommandLine;

internal static partial class Commands
{
    public static Command BsPatchCommand()
    {
        var oldFileArg = new Argument<string>("oldfile") { Description = "Original file (input)" };
        var deltaFileArg = new Argument<string>("deltafile") { Description = "Delta file (input)" };
        var newFileArg = new Argument<string>("newfile") { Description = "New file (output)" };

        var command = new Command("bspatch", "Apply a BSDIFF-compatible delta (patch) to an original file and generate an output file")
        {
            oldFileArg,
            deltaFileArg,
            newFileArg,
        };

        command.SetAction(parseResult =>
        {
            var oldFile = parseResult.GetRequiredValue(oldFileArg);
            var newFile = parseResult.GetRequiredValue(newFileArg);
            var deltaFile = parseResult.GetRequiredValue(deltaFileArg);
            Console.WriteLine("Applying BsDiff delta between");
            Console.WriteLine($@"Old file:   ""{oldFile}""");
            Console.WriteLine($@"Delta file: ""{deltaFile}""");
            Console.WriteLine();
            try
            {
                Stopwatch sw;
                {
                    using var fsInput = File.OpenRead(oldFile);
                    using var fsDelta = MemoryMappedFile.CreateFromFile(deltaFile, FileMode.Open, null, 0, MemoryMappedFileAccess.Read);
                    using var fsOutput = File.Create(newFile);
                    sw = Stopwatch.StartNew();
                    BsDiff.Patch.Apply(fsInput, OpenPatch, fsOutput);
                    sw.Stop();

                    Stream OpenPatch(long offset, long length) => fsDelta.CreateViewStream(offset, length, MemoryMappedFileAccess.Read);
                }

                Console.WriteLine($"Finished in {sw.Elapsed.Humanize()} [{sw.Elapsed}]");
                Console.WriteLine($@"New file: ""{newFile}""");
            }
            catch
            {
                Console.Error.WriteLine("Failed to apply delta");
                throw;
            }
            return 0;
        });

        return command;
    }
}