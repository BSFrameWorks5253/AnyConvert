using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → CUR.</summary>
public sealed class AvifToCurLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to CUR";
}
