using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → 3GP.</summary>
public sealed class M2tsToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to 3GP";
}
