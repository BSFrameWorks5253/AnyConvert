using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → AIFF.</summary>
public sealed class CafToAiffLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to AIFF";
}
