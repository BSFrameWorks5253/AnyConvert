using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → JPEG XL.</summary>
public sealed class IlbmToJxlLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to JPEG XL";
}
