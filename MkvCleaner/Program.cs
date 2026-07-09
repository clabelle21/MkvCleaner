/// <summary>
/// MKV Cleaner Tool
/// Example usage:
/// mkvcleaner.exe "path/to/file.mkv" --strip-non-english-audio --strip-non-english-subtitles --strip-chapters --strip-global-tags
/// 
/// The below command will use the default options to strip non-English audio and subtitle tracks, chapter information, and global 
/// tags from the specified MKV file:
/// mkvcleaner.exe "path/to/file.mkv"
/// 
/// To publish: dotnet publish -c Release -r linux-musl-x64 --self-contained true -p:PublishSingleFile=true
/// </summary>
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MkvCleaner;
using MkvCleaner.Logging;

class Program
{
    static void Main(string[] args)
    {
        var logPath = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "logs",
                "mkvcleaner.log"));
        var services = new ServiceCollection()
            .AddLogging(builder =>
            {
                builder.AddSimpleConsole(options =>
                {
                    options.SingleLine = true;
                    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
                    options.IncludeScopes = false;
                });
                builder.AddProvider(new FileLoggerProvider(logPath));
                builder.SetMinimumLevel(LogLevel.Information);
            })
            .BuildServiceProvider();
        var logger = services.GetRequiredService<ILogger<Program>>();

        logger.LogInformation($"Log file: {Path.Join(AppContext.BaseDirectory, "..", "logs", "mkvcleaner.log")}");
        logger.LogInformation($"Starting MKV Cleaner Tool ...");

        MkvCleanerRequest request = null!;

        try
        {
            request = new MkvCleanerRequest(args, services.GetRequiredService<ILogger<MkvCleanerRequest>>());
        }
        catch(Exception ex) 
        {
            logger.LogError(ex, ex.Message);
            logger.LogError(ex, ex.StackTrace);
            return;
        }

        if(request is null) { return; }

        logger.LogInformation($"Path to mkvmerge: '{request.MkvMergeToolPath}'");

        foreach(var filePath in request.FilePaths)
        {
            var dir = Path.GetDirectoryName(filePath)!;
            var ext = Path.GetExtension(filePath);
            var outputFilePath = filePath;
            var tempFilePath = Path.Join(dir, Path.GetFileName(Path.GetTempFileName()) + ext);

            try
            {
                logger.LogInformation($"Processing file: '{filePath}' ...");
                File.Move(filePath, tempFilePath);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                logger.LogError(ex, ex.StackTrace);
                return;
            }

            if (!File.Exists(tempFilePath)) { logger.LogInformation("Failed to create temporary file."); return; }

            try
            {
                Clean(request.MkvMergeToolPath, tempFilePath, outputFilePath, logger);
                if (File.Exists(tempFilePath)) File.Delete(tempFilePath);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                logger.LogError(ex, ex.StackTrace);
                if (File.Exists(tempFilePath))
                {
                    logger.LogInformation($"Restoring original file from temporary file ...");
                    File.Move(tempFilePath, filePath);
                }
                return;
            }
        }
    }

    static void Clean(string mkvMergeToolPath, string inputFilePath, string outputFilePath, ILogger<Program> logger)
    {
        var mkvMergeClient = new MkvMergeClient(mkvMergeToolPath);
        logger.LogInformation($"Extracting English audio and subtitle track IDs from MKV file ...");
        var englishAudioTracks = mkvMergeClient.GetEnglishAudioTrackIds(inputFilePath);
        var englishSubTracks = mkvMergeClient.GetEnglishSubtitleTrackIds(inputFilePath);

        var mkvMergeOptions = new MkvMergeOptions
        {
            InputFilePath = inputFilePath,
            OutputFilePath = outputFilePath,
            AudioTracks = englishAudioTracks.ToArray(),
            SubtitleTracks = englishSubTracks.ToArray(),
            NoGlobalTags = true,
            NoChapters = true,
        };

        logger.LogInformation($"Merging MKV file with the following options: {mkvMergeOptions} ...");
        var output = mkvMergeClient.Merge(mkvMergeOptions);
        logger.LogInformation(output);
    }
}

