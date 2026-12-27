using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → CAF.</summary>
public sealed class TsToCafLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to CAF";
}
