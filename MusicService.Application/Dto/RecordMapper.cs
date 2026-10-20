using MusicService.Music.Domain;
using MusicService.SharedKernel;
using System.Collections.Frozen;

namespace MusicService.Application.Dto
{
    internal static class RecordMapper
    {
        public static RecordDto ToDto(this Record obj) => new(
            Id: obj.Id,
            SongId: obj.SongId,
            Type: obj.Type.Code,
            Subtitle: obj.Subtitle,
            Language: obj.Language?.Code,
            ReleaseDate: obj.ReleaseDate.ToDto(),
            Genres: [.. obj.Genres.Select(static g => g.Code)],
            MainArtistIds: obj.MainArtistIds,
            FeatArtistIds: obj.FeatArtistIds,
            DurationMs: (long)obj.Duration.TotalMilliseconds,
            VideoToAudioOffsetMs: (long)obj.VideoToAudioOffset.TotalMilliseconds,
            Audio: [.. obj.Audio.Select(ToDto)],
            Video: [.. obj.Video.Select(ToDto)]);

        public static Record ToDomain(
            this RecordRequestData obj,
            Guid songId,
            TimeSpan duration,
            IReadOnlyCollection<AudioTrack> audio,
            IReadOnlyCollection<VideoTrack>? video = null,
            Guid? id = null,
            string? coverUrl = null) => new()
        {
            Id = id ?? Guid.NewGuid(),
            SongId = songId,
            Type = new RecordType(obj.Type),
            Subtitle = obj.Subtitle,
            Language = obj.Language is { Length: > 0 } l ? new LanguageCode(l) : null,
            ReleaseDate = obj.ReleaseDate.ToPartialDate(),
            Genres = [.. (obj.Genres ?? []).Select(static g => new Genre(g))],
            MainArtistIds = obj.MainArtistIds ?? [],
            FeatArtistIds = obj.FeatArtistIds ?? [],
            Duration = duration,
            VideoToAudioOffset = TimeSpan.FromMilliseconds(obj.VideoToAudioOffsetMs),
            Audio = audio,
            Video = video ?? [],
            CoverUrl = coverUrl,
        };

        private static AudioTrackDto ToDto(AudioTrack t) => new(
        Quality: t.Quality.ToString().ToLowerInvariant(),
        Label: AudioLabels[t.Quality],
        Codec: t.Codec,
        BitrateKbps: t.BitrateKbps);

        private static readonly FrozenDictionary<AudioQuality, string> AudioLabels =
            new Dictionary<AudioQuality, string>
            {
                [AudioQuality.Low] = "Low",
                [AudioQuality.Medium] = "Medium",
                [AudioQuality.High] = "High",
                [AudioQuality.Lossless] = "Lossless",
            }.ToFrozenDictionary();

        private static VideoTrackDto ToDto(VideoTrack t) => new(
        Quality: t.Quality.ToString().ToLowerInvariant(),
        Label: LabelFor(t.Quality, t.Height),
        Codec: t.Codec,
        BitrateKbps: t.BitrateKbps,
        Width: t.Width,
        Height: t.Height,
        FrameRate: t.FrameRate);

        // Label не выводится из Height напрямую: SD — «480p / 576p» (PAL/NTSC),
        // и для letterbox-вариантов (1920×1038) пользователь ждёт «1080p», а не «1038p».
        private static string LabelFor(VideoQuality quality, int height) => quality switch
        {
            VideoQuality.ULD => "144p",
            VideoQuality.LD => "240p",
            VideoQuality.MD => "360p",
            VideoQuality.SD => "480p",
            VideoQuality.HD => "720p",
            VideoQuality.FHD => "1080p",
            VideoQuality.QHD => "2K",
            VideoQuality.UHD => "4K",
            VideoQuality.FUHD => "8K",
            _ => $"{height}p",
        };
    }
}
