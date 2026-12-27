using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → AIFF.</summary>
public sealed class M2tsToAiffLogic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to AIFF";
}
