using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → GIF.</summary>
public sealed class ApngToGifLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to GIF";
}
