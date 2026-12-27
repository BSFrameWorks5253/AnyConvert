using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → XBM.</summary>
public sealed class SgiToXbmLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to XBM";
}
