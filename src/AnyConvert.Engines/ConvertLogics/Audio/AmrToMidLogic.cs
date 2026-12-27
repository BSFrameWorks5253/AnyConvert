using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → MIDI.</summary>
public sealed class AmrToMidLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to MIDI";
}
