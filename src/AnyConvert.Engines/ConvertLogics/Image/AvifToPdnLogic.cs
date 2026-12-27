using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → Paint.NET (PDN).</summary>
public sealed class AvifToPdnLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to Paint.NET (PDN)";
}
