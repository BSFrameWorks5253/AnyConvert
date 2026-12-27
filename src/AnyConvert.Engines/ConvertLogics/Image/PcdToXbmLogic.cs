using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → XBM.</summary>
public sealed class PcdToXbmLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to XBM";
}
