using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → WEBP.</summary>
public sealed class XpmToWebpLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to WEBP";
}
