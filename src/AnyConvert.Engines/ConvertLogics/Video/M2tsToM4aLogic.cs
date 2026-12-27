using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → M4A.</summary>
public sealed class M2tsToM4aLogic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to M4A";
}
