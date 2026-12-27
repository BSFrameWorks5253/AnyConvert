using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → M4B.</summary>
public sealed class TsToM4bLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to M4B";
}
