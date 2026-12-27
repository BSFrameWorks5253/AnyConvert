using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → Valve Texture (VTF).</summary>
public sealed class JxlToVtfLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to Valve Texture (VTF)";
}
