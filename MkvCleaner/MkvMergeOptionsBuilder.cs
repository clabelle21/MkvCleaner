using System.Text;

namespace MkvCleaner
{
    public class MkvMergeOptionsBuilder
    {

        private readonly StringBuilder _arguments = new ();

        public MkvMergeOptionsBuilder OutputFilePath(string outputFilePath)
        {
            _arguments.Append($"-o \"{outputFilePath}\" ");
            return this;
        }

        public MkvMergeOptionsBuilder InputFilePath(string inputFilePath)
        {
            _arguments.Append($"\"{inputFilePath}\" ");
            return this;
        }

        public MkvMergeOptionsBuilder AudioTracks(int[] subtitleTracks)
        {
            if (subtitleTracks.Any())
            {
                var tracks = string.Join(",", subtitleTracks);
                _arguments.Append($"--audio-tracks {tracks} ");
            }

            return this;
        }

        public MkvMergeOptionsBuilder SubtitleTracks(int[] subtitleTracks)
        {
            if(subtitleTracks.Any())
            {
                var tracks = string.Join(",", subtitleTracks);
                _arguments.Append($"--subtitle-tracks {tracks} ");
            }
            
            return this;
        }

        public MkvMergeOptionsBuilder NoChapters(bool noChapters = true)
        {
            _arguments.Append($"--no-chapters ");
            return this;
        }

        public MkvMergeOptionsBuilder NoGlobalTags(bool noGlobalTags = true)
        {
            _arguments.Append($"--no-global-tags ");
            return this;
        }

        public string Build()
        {
            var args = _arguments.ToString();
            _arguments.Clear();
            return args;
        }

        public string Build(MkvMergeOptions options)
        {
            return OutputFilePath(options.OutputFilePath ?? throw new ArgumentException(nameof(options.OutputFilePath)))
                .AudioTracks(options.AudioTracks)
                .SubtitleTracks(options.SubtitleTracks)
                .NoChapters(options.NoChapters)
                .NoGlobalTags(options.NoGlobalTags)
                .InputFilePath(options.InputFilePath ?? throw new ArgumentException(nameof(options.InputFilePath)))
                .Build();
        }
    }
}
