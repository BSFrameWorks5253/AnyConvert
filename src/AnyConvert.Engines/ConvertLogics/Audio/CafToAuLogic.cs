using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → AU.</summary>
public sealed class CafToAuLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to AU";
}
