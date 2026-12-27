using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → M4V.</summary>
public sealed class M2tsToM4vLogic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to M4V";
}
