using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → ICO.</summary>
public sealed class AvifToIcoLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to ICO";
}
