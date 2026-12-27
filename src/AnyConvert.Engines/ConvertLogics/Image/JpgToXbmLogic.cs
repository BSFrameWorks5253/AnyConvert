using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → XBM.</summary>
public sealed class JpgToXbmLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to XBM";
}
