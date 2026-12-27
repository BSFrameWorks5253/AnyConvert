using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → CAF.</summary>
public sealed class M2tsToCafLogic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to CAF";
}
