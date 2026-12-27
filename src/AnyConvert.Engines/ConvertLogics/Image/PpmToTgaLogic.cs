using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → TGA.</summary>
public sealed class PpmToTgaLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to TGA";
}
