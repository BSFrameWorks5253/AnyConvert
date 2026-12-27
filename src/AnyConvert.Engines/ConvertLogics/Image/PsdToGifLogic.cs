using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → GIF.</summary>
public sealed class PsdToGifLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to GIF";
}
