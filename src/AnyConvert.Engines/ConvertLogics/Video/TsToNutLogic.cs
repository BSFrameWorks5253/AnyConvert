using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → NUT.</summary>
public sealed class TsToNutLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to NUT";
}
