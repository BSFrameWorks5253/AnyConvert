using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → M2TS.</summary>
public sealed class NutToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to M2TS";
}
