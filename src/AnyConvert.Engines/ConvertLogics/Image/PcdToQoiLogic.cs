using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → QOI.</summary>
public sealed class PcdToQoiLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to QOI";
}
