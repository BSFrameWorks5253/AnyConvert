using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → AIFF.</summary>
public sealed class DtsToAiffLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to AIFF";
}
