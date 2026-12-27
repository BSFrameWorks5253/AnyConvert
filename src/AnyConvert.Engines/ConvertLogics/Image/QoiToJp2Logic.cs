using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → JPEG 2000.</summary>
public sealed class QoiToJp2Logic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to JPEG 2000";
}
