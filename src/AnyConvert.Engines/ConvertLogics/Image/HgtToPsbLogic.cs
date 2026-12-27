using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → PSB.</summary>
public sealed class HgtToPsbLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to PSB";
}
