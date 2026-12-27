using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → XBM.</summary>
public sealed class DdsToXbmLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to XBM";
}
