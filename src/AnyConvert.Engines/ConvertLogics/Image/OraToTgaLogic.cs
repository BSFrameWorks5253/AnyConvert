using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → TGA.</summary>
public sealed class OraToTgaLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to TGA";
}
