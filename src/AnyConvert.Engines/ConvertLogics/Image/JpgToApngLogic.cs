using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → APNG.</summary>
public sealed class JpgToApngLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to APNG";
}
