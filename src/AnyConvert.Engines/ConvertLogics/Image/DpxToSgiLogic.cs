using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → SGI.</summary>
public sealed class DpxToSgiLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to SGI";
}
