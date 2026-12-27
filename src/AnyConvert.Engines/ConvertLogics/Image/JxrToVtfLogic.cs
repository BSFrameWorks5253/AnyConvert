using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → Valve Texture (VTF).</summary>
public sealed class JxrToVtfLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to Valve Texture (VTF)";
}
