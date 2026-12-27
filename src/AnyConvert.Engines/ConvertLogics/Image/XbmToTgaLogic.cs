using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → TGA.</summary>
public sealed class XbmToTgaLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to TGA";
}
