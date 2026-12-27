using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → TGA.</summary>
public sealed class DpxToTgaLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to TGA";
}
