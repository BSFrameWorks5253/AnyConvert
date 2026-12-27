using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → FLAC.</summary>
public sealed class WmvToFlacLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to FLAC";
}
