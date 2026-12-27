using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → WEBP.</summary>
public sealed class MngToWebpLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to WEBP";
}
