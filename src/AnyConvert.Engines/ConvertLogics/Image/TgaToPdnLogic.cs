using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → Paint.NET (PDN).</summary>
public sealed class TgaToPdnLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to Paint.NET (PDN)";
}
