using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → FLAC.</summary>
public sealed class IvfToFlacLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to FLAC";
}
