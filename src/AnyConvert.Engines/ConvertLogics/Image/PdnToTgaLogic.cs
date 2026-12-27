using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → TGA.</summary>
public sealed class PdnToTgaLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to TGA";
}
