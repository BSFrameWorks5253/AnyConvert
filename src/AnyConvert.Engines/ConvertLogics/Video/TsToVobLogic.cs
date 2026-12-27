using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → VOB.</summary>
public sealed class TsToVobLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to VOB";
}
