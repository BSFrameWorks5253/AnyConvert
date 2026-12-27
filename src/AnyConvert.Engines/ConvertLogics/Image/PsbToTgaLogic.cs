using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → TGA.</summary>
public sealed class PsbToTgaLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to TGA";
}
