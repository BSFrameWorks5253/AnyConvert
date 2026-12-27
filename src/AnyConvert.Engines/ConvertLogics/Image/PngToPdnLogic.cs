using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → Paint.NET (PDN).</summary>
public sealed class PngToPdnLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to Paint.NET (PDN)";
}
