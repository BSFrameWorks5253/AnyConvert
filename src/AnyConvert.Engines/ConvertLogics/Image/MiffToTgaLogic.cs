using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → TGA.</summary>
public sealed class MiffToTgaLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to TGA";
}
