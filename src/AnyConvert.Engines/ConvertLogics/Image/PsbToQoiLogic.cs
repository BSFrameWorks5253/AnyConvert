using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → QOI.</summary>
public sealed class PsbToQoiLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to QOI";
}
