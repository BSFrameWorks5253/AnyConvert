using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → TGA.</summary>
public sealed class HeicToTgaLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to TGA";
}
