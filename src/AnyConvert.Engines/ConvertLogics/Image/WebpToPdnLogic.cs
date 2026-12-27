using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → Paint.NET (PDN).</summary>
public sealed class WebpToPdnLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to Paint.NET (PDN)";
}
