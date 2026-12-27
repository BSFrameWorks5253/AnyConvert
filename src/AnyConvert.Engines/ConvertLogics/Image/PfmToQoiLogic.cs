using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → QOI.</summary>
public sealed class PfmToQoiLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to QOI";
}
