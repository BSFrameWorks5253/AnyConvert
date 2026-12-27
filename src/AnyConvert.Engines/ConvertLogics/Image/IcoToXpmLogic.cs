using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → XPM.</summary>
public sealed class IcoToXpmLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to XPM";
}
