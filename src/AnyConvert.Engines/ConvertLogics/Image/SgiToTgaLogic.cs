using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → TGA.</summary>
public sealed class SgiToTgaLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to TGA";
}
