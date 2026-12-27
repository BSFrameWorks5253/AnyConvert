using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → TGA.</summary>
public sealed class ExrToTgaLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to TGA";
}
