using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → SGI.</summary>
public sealed class AvifToSgiLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to SGI";
}
