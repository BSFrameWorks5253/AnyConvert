using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → PSD.</summary>
public sealed class FitsToPsdLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to PSD";
}
