using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → TGA.</summary>
public sealed class JxrToTgaLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to TGA";
}
