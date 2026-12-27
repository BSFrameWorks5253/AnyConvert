using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → GIF.</summary>
public sealed class MngToGifLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to GIF";
}
