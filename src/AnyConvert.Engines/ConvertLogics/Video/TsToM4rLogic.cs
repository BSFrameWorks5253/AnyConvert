using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → M4R.</summary>
public sealed class TsToM4rLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to M4R";
}
