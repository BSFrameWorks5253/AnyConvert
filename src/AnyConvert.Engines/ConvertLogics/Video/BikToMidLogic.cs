using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → MIDI.</summary>
public sealed class BikToMidLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to MIDI";
}
