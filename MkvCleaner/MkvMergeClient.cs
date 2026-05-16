using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MkvCleaner
{
    /*
     var directoryPath = @"C:\Users\chris\Downloads\Test\Season 01";
var searchPattern = "*.mkv";

var files = Directory.GetFiles(directoryPath, searchPattern, SearchOption.TopDirectoryOnly);

MkvMergeClient mkvMergeClient = new MkvMergeClient();

foreach (var file in files)
{
    var fileName = Path.GetFileName(file);
    var dir = Path.GetDirectoryName(file);

    var options = new MkvMergeOptions
    {
        InputFilePath = file,
        OutputFilePath = Path.Combine(dir, "Converted", fileName),
        SubtitleTracksToKeep = new int[] { 2 }
    };

    var result = mkvMergeClient.Merge(options);
    Console.WriteLine(result);
}
     
     */

    public class MkvMergeTrackProperties
    {
        public string? language { get; set; }
    }

    public class MkvMergeTrackInfo
    {
        public string type { get; set; } = "";
        public int id { get; set; }
        public MkvMergeTrackProperties properties { get; set; } = new();
    }

    public class MkvMergeInfo
    {
        public List<MkvMergeTrackInfo> tracks { get; set; } = new();
    }

    public class MkvMergeClient
    {
        private ProcessStartInfo _processStartInfo;
        private Process _process;
        //private const string DEFAULT_MKV_TOOL_PATH = @"C:\Program Files\MKVToolNix\mkvmerge.exe";
        private const string DEFAULT_MKV_TOOL_PATH = "mkvmerge";

        public MkvMergeClient(string? mkvToolPath = null)
        {
            _processStartInfo = new ProcessStartInfo
            {
                FileName = mkvToolPath ?? DEFAULT_MKV_TOOL_PATH,
                //Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };


            _process = new Process { StartInfo = _processStartInfo };
        }

        public string Merge(MkvMergeOptions options)
        {
            _processStartInfo.Arguments = new MkvMergeOptionsBuilder().Build(options).Trim();

            _process.Start();
            string output = _process.StandardOutput.ReadToEnd();
            string error = _process.StandardError.ReadToEnd();
            _process.WaitForExit();
            if (_process.ExitCode != 0)
            {
                throw new Exception($"mkvmerge failed with error: {error}");
            }

            return output.ToString();
        }

        public IReadOnlyList<int> GetEnglishAudioTrackIds(string inputFilePath)
        {
            var info = GetMediaMetadata(inputFilePath);

            if (info == null)
                return Array.Empty<int>();

            var englishTracks = info.tracks
                .Where(t => t.type.Equals("audio", StringComparison.OrdinalIgnoreCase))
                .Where(t =>
                    t.properties.language != null &&
                    (t.properties.language.Equals("eng", StringComparison.OrdinalIgnoreCase) ||
                     t.properties.language.Equals("en", StringComparison.OrdinalIgnoreCase)))
                .Select(t => t.id)
                .ToList();

            Console.WriteLine("Indexes of english audio tracks detected in .mkv file: " +
                string.Join(",", englishTracks));

            return englishTracks;
        }

        public IReadOnlyList<int> GetEnglishSubtitleTrackIds(string inputFilePath)
        {
            var info = GetMediaMetadata(inputFilePath);

            if (info == null)
                return Array.Empty<int>();

            var englishTracks = info.tracks
                .Where(t => t.type.Equals("subtitles", StringComparison.OrdinalIgnoreCase))
                .Where(t =>
                    t.properties.language != null &&
                    (t.properties.language.Equals("eng", StringComparison.OrdinalIgnoreCase) ||
                     t.properties.language.Equals("en", StringComparison.OrdinalIgnoreCase)))
                .Select(t => t.id)
                .ToList();

            Console.WriteLine("Indexes of english subtitle tracks detected in .mkv file: " + 
                string.Join(",", englishTracks));

            return englishTracks;
        }

        public MkvMergeInfo? GetMediaMetadata(string inputFilePath)
        {
            var psi = new ProcessStartInfo
            {
                FileName = _processStartInfo.FileName,
                Arguments = $"-J \"{inputFilePath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            using var process = new Process { StartInfo = psi };

            process.Start();

            var json = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            if (process.ExitCode != 0)
                throw new Exception($"mkvmerge identify failed: {error}");

            return JsonSerializer.Deserialize<MkvMergeInfo>(json);
        }
    }
}
