using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → PSD.</summary>
public sealed class HdrToPsdLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to PSD";
}
