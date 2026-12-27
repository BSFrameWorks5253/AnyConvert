using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → XPM.</summary>
public sealed class SgiToXpmLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to XPM";
}
