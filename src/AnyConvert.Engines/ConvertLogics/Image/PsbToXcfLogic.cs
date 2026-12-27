using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → GIMP (XCF).</summary>
public sealed class PsbToXcfLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to GIMP (XCF)";
}
