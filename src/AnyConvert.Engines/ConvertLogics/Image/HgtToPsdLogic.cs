using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → PSD.</summary>
public sealed class HgtToPsdLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to PSD";
}
