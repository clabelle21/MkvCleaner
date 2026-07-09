using Microsoft.Extensions.Logging;
using System.CommandLine;

namespace MkvCleaner
{
    internal class MkvCleanerRequest
    {
        private readonly ILogger<MkvCleanerRequest> _logger;
        //private const string DEFAULT_MKV_TOOL_PATH = @"C:\Program Files\MKVToolNix\mkvmerge.exe";
        private const string DEFAULT_MKV_TOOL_PATH = "mkvmerge";

        public string MkvMergeToolPath { get; private set; }
        public string[] FilePaths { get; private set; }
        public bool StripNonEnglishAudio { get; private set; }
        public bool StripNonEnglishSubtitles { get; private set; }
        public bool StripChapters { get; private set; }
        public bool StripGlobalTags { get; private set; }

        public MkvCleanerRequest(string[] args, ILogger<MkvCleanerRequest> logger)
        {
            _logger = logger;
            MkvMergeToolPath = string.Empty;
            FilePaths = [];
            StripNonEnglishAudio = true;
            StripNonEnglishSubtitles = true;
            StripChapters = true;
            StripGlobalTags = true;

            Parse(args);
        }

        private void Parse(string[] args)
        {
            var inputPathArg = new Argument<string>("input-path") { Description = "The path to the file or folder to process" };
            var mkvMergeToolPathArg = new Argument<string>("mkvMergePath")
            {
                Description = "The path to the mkvmerge tool",
                DefaultValueFactory = _ => DEFAULT_MKV_TOOL_PATH
            };
            var stripNonEnglishAudio = new Option<bool>("--strip-non-english-audio")
            {
                Description = "Whether to strip non-English audio tracks from the MKV file",
                DefaultValueFactory = _ => true
            };
            var stripNonEnglishSubtitles = new Option<bool>("--strip-non-english-subtitles")
            {
                Description = "Whether to strip non-English subtitle tracks from the MKV file",
                DefaultValueFactory = _ => true
            };
            var stripChapters = new Option<bool>("--strip-chapters")//,-s);
            {
                Description = "Whether to strip chapter information from the MKV file",
                DefaultValueFactory = _ => true
            };
            var stripGlobalTags = new Option<bool>("--strip-global-tags")
            {
                Description = "Whether to strip global tags from the MKV file",
                DefaultValueFactory = _ => true
            };
            var rootCommand = new RootCommand("MKV Cleaner Tool")
            {
                inputPathArg,
                mkvMergeToolPathArg,
                stripNonEnglishAudio,
                stripNonEnglishSubtitles,
                stripChapters,
                stripGlobalTags
            };
            var parseResult = rootCommand.Parse(args);

            // Validate and process input path argument
            string inputPath;
            try
            {
                inputPath = parseResult.GetValue<string>(inputPathArg) ?? throw new ArgumentException();
            }
            catch
            {
                throw new ArgumentException("No argument provided for input path. " +
                    "Please provide the path to the file/folder to process as the first argument, " +
                    "or use --input-path=\"file or folder path\".");
            }

            if (File.Exists(inputPath))
            {
                // input is single file
                // check if it is an mkv file
                if (Path.GetExtension(inputPath).Equals(".mkv", StringComparison.InvariantCultureIgnoreCase))
                {
                    FilePaths = FilePaths.Append(inputPath).ToArray();
                }
            }
            else if (Directory.Exists(inputPath))
            {
                // input is folder - get all mkv files in folder and subfolders
                var files = Directory.GetFiles(inputPath, "*.*", SearchOption.AllDirectories)
                    .Where(f => f.EndsWith(".mkv", StringComparison.InvariantCultureIgnoreCase))
                    .ToArray();
                FilePaths = FilePaths.Concat(files).ToArray();
            }
            else
            {
                throw new FileNotFoundException($"The file '{inputPath}' does not exist.", inputPath);
            }

            // Validate and process mkv merge tool path argument
            MkvMergeToolPath = parseResult.GetValue<string>(mkvMergeToolPathArg) ?? DEFAULT_MKV_TOOL_PATH;

            if (string.IsNullOrWhiteSpace(MkvMergeToolPath) &&
                !MkvMergeToolPath.Equals(DEFAULT_MKV_TOOL_PATH, StringComparison.InvariantCultureIgnoreCase))
            {
                if (!File.Exists(MkvMergeToolPath))
                {
                    throw new FileNotFoundException($"The path for mkv merge tool '{MkvMergeToolPath}' does not exist.", MkvMergeToolPath);
                }
            }

            // Assign remaining options
            StripNonEnglishAudio = parseResult.GetValue<bool>(stripNonEnglishAudio);
            StripNonEnglishSubtitles = parseResult.GetValue<bool>(stripNonEnglishSubtitles);
            StripChapters = parseResult.GetValue<bool>(stripChapters);
            StripGlobalTags = parseResult.GetValue<bool>(stripGlobalTags);
        }
    }
}
