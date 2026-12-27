using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → 3GP.</summary>
public sealed class TsToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to 3GP";
}
