using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → MIDI.</summary>
public sealed class IvfToMidLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to MIDI";
}
