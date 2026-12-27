using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → Paint.NET (PDN).</summary>
public sealed class BmpToPdnLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to Paint.NET (PDN)";
}
