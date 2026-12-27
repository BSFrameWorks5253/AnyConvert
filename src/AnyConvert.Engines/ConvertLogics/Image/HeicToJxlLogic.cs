using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → JPEG XL.</summary>
public sealed class HeicToJxlLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to JPEG XL";
}
