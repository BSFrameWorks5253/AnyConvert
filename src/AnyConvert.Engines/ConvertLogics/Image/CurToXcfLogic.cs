using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → GIMP (XCF).</summary>
public sealed class CurToXcfLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to GIMP (XCF)";
}
