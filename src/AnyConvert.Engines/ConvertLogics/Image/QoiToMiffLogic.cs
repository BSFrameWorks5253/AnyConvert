using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → MIFF.</summary>
public sealed class QoiToMiffLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to MIFF";
}
