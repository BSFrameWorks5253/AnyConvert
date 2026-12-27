using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → TGA.</summary>
public sealed class MngToTgaLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to TGA";
}
