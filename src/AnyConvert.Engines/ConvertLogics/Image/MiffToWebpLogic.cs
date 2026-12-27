using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → WEBP.</summary>
public sealed class MiffToWebpLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to WEBP";
}
