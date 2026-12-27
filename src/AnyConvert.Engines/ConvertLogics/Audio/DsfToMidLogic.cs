using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → MIDI.</summary>
public sealed class DsfToMidLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to MIDI";
}
