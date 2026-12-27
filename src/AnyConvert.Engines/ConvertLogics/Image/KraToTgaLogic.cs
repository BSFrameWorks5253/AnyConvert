using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → TGA.</summary>
public sealed class KraToTgaLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to TGA";
}
