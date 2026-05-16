namespace MkvCleaner
{
    public class MkvMergeOptions
    {
        public string? OutputFilePath { get; set; }
        public string? InputFilePath { get; set; }
        public int[] AudioTracks { get; set; } = []; // default empty (keep all)
        public int[] SubtitleTracks { get; set; } = []; // default empty (keep all)
        public bool NoChapters { get; set; } = false;
        public bool NoGlobalTags { get; set; } = false;

        public override string ToString()
        {
            return System.Text.Json.JsonSerializer.Serialize(this);
        }
    }
}
