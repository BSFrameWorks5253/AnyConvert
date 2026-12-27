using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → OGG.</summary>
public sealed class TsToOggLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to OGG";
}
