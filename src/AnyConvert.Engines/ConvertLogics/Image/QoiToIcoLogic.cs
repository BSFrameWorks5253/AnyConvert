using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → ICO.</summary>
public sealed class QoiToIcoLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to ICO";
}
