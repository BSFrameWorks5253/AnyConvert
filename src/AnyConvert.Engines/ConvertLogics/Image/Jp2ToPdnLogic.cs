using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG 2000 → Paint.NET (PDN).</summary>
public sealed class Jp2ToPdnLogic : ConversionPairLogicBase
{
    public override string From => "jp2";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG 2000 to Paint.NET (PDN)";
}
