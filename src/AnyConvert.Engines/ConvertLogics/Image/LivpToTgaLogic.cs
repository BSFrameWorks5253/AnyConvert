using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → TGA.</summary>
public sealed class LivpToTgaLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to TGA";
}
