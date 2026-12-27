using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → FLAC.</summary>
public sealed class DffToFlacLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to FLAC";
}
