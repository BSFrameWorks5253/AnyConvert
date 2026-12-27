using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → PNG.</summary>
public sealed class PsdToPngLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to PNG";
}
