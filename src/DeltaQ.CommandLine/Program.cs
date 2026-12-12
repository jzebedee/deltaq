using System;
using System.CommandLine;
using DeltaQ.CommandLine;

var root = new RootCommand("DeltaQ binary diff and patch tool")
{
#if FUZZ
    Commands.FuzzCommand(),
#endif
    Commands.BsDiffCommand(),
    Commands.BsPatchCommand(),
};

// No subcommand
root.SetAction(_ =>
{
    Console.WriteLine($"DeltaQ {typeof(Program).Assembly.GetName().Version}");
    Console.WriteLine();
    Console.WriteLine("Specify --help for a list of available options and commands.");
    return 0;
});

return root.Parse(args).Invoke();
