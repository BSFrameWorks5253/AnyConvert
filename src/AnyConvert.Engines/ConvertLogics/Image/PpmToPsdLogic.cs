using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → PSD.</summary>
public sealed class PpmToPsdLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to PSD";
}
