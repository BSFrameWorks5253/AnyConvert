using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → PSB.</summary>
public sealed class AvifToPsbLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to PSB";
}
