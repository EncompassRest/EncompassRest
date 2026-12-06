#nullable enable
using System;
using System.IO;

namespace EncompassRest
{
    /// <summary>
    /// Command line options for the entity generator.
    /// </summary>
    internal sealed class GeneratorOptions
    {
        private const string SolutionFileName = "EncompassRest.sln";

        /// <summary>
        /// The folder holding the saved schema snapshot.
        /// </summary>
        public string SnapshotPath { get; }

        /// <summary>
        /// The EncompassRest project folder the models, enums and field descriptor files are written to.
        /// </summary>
        public string OutputPath { get; }

        /// <summary>
        /// Whether to download a fresh schema snapshot from Encompass before generating.
        /// </summary>
        public bool RefreshSnapshot { get; }

        /// <summary>
        /// Whether to only refresh the snapshot without regenerating any source files.
        /// </summary>
        public bool SnapshotOnly { get; }

        private GeneratorOptions(string snapshotPath, string outputPath, bool refreshSnapshot, bool snapshotOnly)
        {
            SnapshotPath = snapshotPath;
            OutputPath = outputPath;
            RefreshSnapshot = refreshSnapshot;
            SnapshotOnly = snapshotOnly;
        }

        /// <summary>
        /// The command line usage text.
        /// </summary>
        public static string Usage => @"Usage: dotnet run --project src/EncompassRest.EntityGenerator -- [options]

Options:
  --refresh-snapshot   Download the loan schema, standard fields and virtual fields from Encompass
                       and save them to the snapshot folder before generating. Credentials are read from
                       the ENCOMPASS_INSTANCE_ID, ENCOMPASS_CLIENT_ID, ENCOMPASS_CLIENT_SECRET and,
                       for the password grant, ENCOMPASS_USERNAME and ENCOMPASS_PASSWORD environment variables.
  --snapshot-only      Save the snapshot without regenerating source files. With --refresh-snapshot,
                       downloads first; otherwise rewrites the existing snapshot in the current format.
  --snapshot <path>    The snapshot folder. Defaults to src/EncompassRest.EntityGenerator/Snapshot.
  --output <path>      The EncompassRest project folder to write to. Defaults to src/EncompassRest.
  --help               Show this help.";

        /// <summary>
        /// Parses the command line arguments. Returns <c>null</c> when help was requested.
        /// </summary>
        /// <param name="args">The command line arguments.</param>
        /// <returns></returns>
        public static GeneratorOptions? Parse(string[] args)
        {
            string? snapshotPath = null;
            string? outputPath = null;
            var refreshSnapshot = false;
            var snapshotOnly = false;
            for (var i = 0; i < args.Length; ++i)
            {
                switch (args[i])
                {
                    case "--refresh-snapshot":
                        refreshSnapshot = true;
                        break;
                    case "--snapshot-only":
                        snapshotOnly = true;
                        break;
                    case "--snapshot":
                        snapshotPath = GetValue(args, ref i);
                        break;
                    case "--output":
                        outputPath = GetValue(args, ref i);
                        break;
                    case "--help":
                    case "-h":
                        return null;
                    default:
                        throw new ArgumentException($"Unknown argument '{args[i]}'.{Environment.NewLine}{Usage}");
                }
            }
            if (snapshotPath == null || outputPath == null)
            {
                var sourceFolder = FindSourceFolder();
                snapshotPath ??= Path.Combine(sourceFolder, "EncompassRest.EntityGenerator", "Snapshot");
                outputPath ??= Path.Combine(sourceFolder, "EncompassRest");
            }

            return new GeneratorOptions(Path.GetFullPath(snapshotPath), Path.GetFullPath(outputPath), refreshSnapshot, snapshotOnly);
        }

        private static string GetValue(string[] args, ref int index)
        {
            if (index + 1 >= args.Length)
            {
                throw new ArgumentException($"Missing value for '{args[index]}'.");
            }
            return args[++index];
        }

        private static string FindSourceFolder()
        {
            foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            {
                var directory = new DirectoryInfo(start);
                while (directory != null)
                {
                    if (File.Exists(Path.Combine(directory.FullName, SolutionFileName)))
                    {
                        return directory.FullName;
                    }
                    var srcFolder = Path.Combine(directory.FullName, "src");
                    if (File.Exists(Path.Combine(srcFolder, SolutionFileName)))
                    {
                        return srcFolder;
                    }
                    directory = directory.Parent;
                }
            }
            throw new InvalidOperationException($"Could not find {SolutionFileName}. Pass --snapshot and --output explicitly.");
        }
    }
}
