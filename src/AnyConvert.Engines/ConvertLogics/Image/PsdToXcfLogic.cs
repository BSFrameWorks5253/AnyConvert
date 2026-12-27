using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → GIMP (XCF).</summary>
public sealed class PsdToXcfLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to GIMP (XCF)";
}
