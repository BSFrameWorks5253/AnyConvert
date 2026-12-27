using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → TGA.</summary>
public sealed class HdrToTgaLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to TGA";
}
