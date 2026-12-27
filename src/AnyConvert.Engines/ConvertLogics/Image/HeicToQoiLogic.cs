using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → QOI.</summary>
public sealed class HeicToQoiLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to QOI";
}
