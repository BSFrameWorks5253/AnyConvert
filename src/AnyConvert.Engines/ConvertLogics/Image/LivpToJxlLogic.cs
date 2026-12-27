using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → JPEG XL.</summary>
public sealed class LivpToJxlLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to JPEG XL";
}
