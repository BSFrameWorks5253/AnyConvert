using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → XPM.</summary>
public sealed class IlbmToXpmLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to XPM";
}
