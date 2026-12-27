using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → WEBP.</summary>
public sealed class JpgToWebpLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to WEBP";
}
