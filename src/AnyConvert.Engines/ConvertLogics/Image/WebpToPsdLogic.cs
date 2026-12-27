using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → PSD.</summary>
public sealed class WebpToPsdLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to PSD";
}
