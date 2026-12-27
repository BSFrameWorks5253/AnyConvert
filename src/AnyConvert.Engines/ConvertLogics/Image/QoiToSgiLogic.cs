using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → SGI.</summary>
public sealed class QoiToSgiLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to SGI";
}
