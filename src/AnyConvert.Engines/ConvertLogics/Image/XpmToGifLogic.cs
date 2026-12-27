using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → GIF.</summary>
public sealed class XpmToGifLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to GIF";
}
