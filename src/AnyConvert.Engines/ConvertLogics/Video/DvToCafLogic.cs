using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → CAF.</summary>
public sealed class DvToCafLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to CAF";
}
