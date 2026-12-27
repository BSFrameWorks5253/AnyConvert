using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → TGA.</summary>
public sealed class PcxToTgaLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to TGA";
}
