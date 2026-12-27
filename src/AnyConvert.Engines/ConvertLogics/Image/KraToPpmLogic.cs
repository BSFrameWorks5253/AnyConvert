using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → PPM.</summary>
public sealed class KraToPpmLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to PPM";
}
