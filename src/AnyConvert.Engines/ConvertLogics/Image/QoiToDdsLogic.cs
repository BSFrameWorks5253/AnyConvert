using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → DDS.</summary>
public sealed class QoiToDdsLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to DDS";
}
