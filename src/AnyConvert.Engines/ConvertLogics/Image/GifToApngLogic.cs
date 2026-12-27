using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → APNG.</summary>
public sealed class GifToApngLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to APNG";
}
