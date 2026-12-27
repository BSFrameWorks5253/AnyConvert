using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → PNG.</summary>
public sealed class QoiToPngLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to PNG";
}
