using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → QOI.</summary>
public sealed class MiffToQoiLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to QOI";
}
