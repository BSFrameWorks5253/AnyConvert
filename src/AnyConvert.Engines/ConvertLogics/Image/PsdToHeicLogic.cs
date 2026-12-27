using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → HEIC.</summary>
public sealed class PsdToHeicLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to HEIC";
}
