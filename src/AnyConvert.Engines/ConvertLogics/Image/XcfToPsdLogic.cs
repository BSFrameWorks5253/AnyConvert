using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → PSD.</summary>
public sealed class XcfToPsdLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to PSD";
}
