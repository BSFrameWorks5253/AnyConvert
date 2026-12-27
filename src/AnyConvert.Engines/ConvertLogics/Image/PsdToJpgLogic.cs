using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → JPG.</summary>
public sealed class PsdToJpgLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to JPG";
}
