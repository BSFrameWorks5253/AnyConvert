using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → MIDI.</summary>
public sealed class ModToMidLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "mid";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to MIDI";
}
