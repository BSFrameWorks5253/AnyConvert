using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → TGA.</summary>
public sealed class FitsToTgaLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to TGA";
}
