using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → JPG.</summary>
public sealed class QoiToJpgLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to JPG";
}
