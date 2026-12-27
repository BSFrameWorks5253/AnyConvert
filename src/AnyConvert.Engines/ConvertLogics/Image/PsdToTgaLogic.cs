using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → TGA.</summary>
public sealed class PsdToTgaLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to TGA";
}
