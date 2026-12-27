using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → GIMP (XCF).</summary>
public sealed class PdnToXcfLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to GIMP (XCF)";
}
