using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → TGA.</summary>
public sealed class RasToTgaLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to TGA";
}
