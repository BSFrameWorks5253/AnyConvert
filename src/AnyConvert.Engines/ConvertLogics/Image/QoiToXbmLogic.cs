using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → XBM.</summary>
public sealed class QoiToXbmLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to XBM";
}
