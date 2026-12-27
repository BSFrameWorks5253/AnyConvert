using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → JPEG XL.</summary>
public sealed class KraToJxlLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to JPEG XL";
}
