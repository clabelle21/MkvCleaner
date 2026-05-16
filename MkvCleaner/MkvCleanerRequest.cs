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
        public string FilePath { get; private set; } = string.Empty;
        public bool StripNonEnglishAudio { get; private set; } = true;
        public bool StripNonEnglishSubtitles { get; private set; } = true;
        public bool StripChapters { get; private set; } = true;
        public bool StripGlobalTags { get; private set; } = true;

        public MkvCleanerRequest(string[] args, ILogger<MkvCleanerRequest> logger)
        {
            _logger = logger;
            var filePathArg = new Argument<string>("file") { Description = "The path to the file to process" };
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
                filePathArg,
                mkvMergeToolPathArg,
                stripNonEnglishAudio,
                stripNonEnglishSubtitles,
                stripChapters,
                stripGlobalTags
            };

            ParseResult parseResult = rootCommand.Parse(args);
            try
            {
                FilePath = parseResult.GetValue<string>(filePathArg) ?? throw new ArgumentException();
            }
            catch
            {
                throw new ArgumentException("No argument provided for file path. " +
                    "Please provide the path to the MKV file to process as the first argument, " +
                    "or use --file=\"filepath\".");
            }
            MkvMergeToolPath = parseResult.GetValue<string>(mkvMergeToolPathArg) ?? DEFAULT_MKV_TOOL_PATH;
            StripNonEnglishAudio = parseResult.GetValue<bool>(stripNonEnglishAudio);
            StripNonEnglishSubtitles = parseResult.GetValue<bool>(stripNonEnglishSubtitles);
            StripChapters = parseResult.GetValue<bool>(stripChapters);
            StripGlobalTags = parseResult.GetValue<bool>(stripGlobalTags);

            if(string.IsNullOrWhiteSpace(MkvMergeToolPath) &&
                !MkvMergeToolPath.Equals(DEFAULT_MKV_TOOL_PATH, StringComparison.InvariantCultureIgnoreCase))
            {
                if (!File.Exists(MkvMergeToolPath))
                {
                    throw new FileNotFoundException($"The path for mkv merge tool '{MkvMergeToolPath}' does not exist.", MkvMergeToolPath);
                }
            }

            if (string.IsNullOrWhiteSpace(FilePath) || !File.Exists(FilePath))
            {
                throw new FileNotFoundException($"The file '{FilePath}' does not exist.", FilePath);
            }
        }
    }
}
