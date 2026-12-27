using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → FLAC.</summary>
public sealed class WmaToFlacLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to FLAC";
}
