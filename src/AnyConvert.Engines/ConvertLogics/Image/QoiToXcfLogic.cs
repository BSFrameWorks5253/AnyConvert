using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → GIMP (XCF).</summary>
public sealed class QoiToXcfLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to GIMP (XCF)";
}
