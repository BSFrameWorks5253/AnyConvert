using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → WEBP.</summary>
public sealed class PsbToWebpLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to WEBP";
}
