using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSS → MIDI.</summary>
public sealed class DssToMidLogic : ConversionPairLogicBase
{
    public override string From => "dss";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSS to MIDI";
}
