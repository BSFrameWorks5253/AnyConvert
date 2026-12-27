using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → TGA.</summary>
public sealed class IcoToTgaLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to TGA";
}
