using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → PPM.</summary>
public sealed class PdnToPpmLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to PPM";
}
