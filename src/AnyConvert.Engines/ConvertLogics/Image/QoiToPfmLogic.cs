using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → PFM.</summary>
public sealed class QoiToPfmLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to PFM";
}
