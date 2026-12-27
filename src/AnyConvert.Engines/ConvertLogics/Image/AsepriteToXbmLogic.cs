using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → XBM.</summary>
public sealed class AsepriteToXbmLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to XBM";
}
