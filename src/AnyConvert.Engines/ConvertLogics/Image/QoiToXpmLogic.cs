using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → XPM.</summary>
public sealed class QoiToXpmLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to XPM";
}
