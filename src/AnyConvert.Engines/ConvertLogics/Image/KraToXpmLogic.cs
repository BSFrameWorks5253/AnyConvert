using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → XPM.</summary>
public sealed class KraToXpmLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to XPM";
}
