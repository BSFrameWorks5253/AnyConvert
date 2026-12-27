using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → JPEG XL.</summary>
public sealed class VtfToJxlLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to JPEG XL";
}
