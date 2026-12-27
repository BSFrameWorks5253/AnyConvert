using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → TS.</summary>
public sealed class NutToTsLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to TS";
}
