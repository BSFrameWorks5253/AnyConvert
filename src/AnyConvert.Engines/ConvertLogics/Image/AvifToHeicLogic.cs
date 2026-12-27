using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → HEIC.</summary>
public sealed class AvifToHeicLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to HEIC";
}
