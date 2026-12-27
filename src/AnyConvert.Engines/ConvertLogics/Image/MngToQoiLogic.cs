using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → QOI.</summary>
public sealed class MngToQoiLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to QOI";
}
