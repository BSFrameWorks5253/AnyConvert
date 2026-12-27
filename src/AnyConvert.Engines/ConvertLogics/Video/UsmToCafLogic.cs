using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → CAF.</summary>
public sealed class UsmToCafLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to CAF";
}
