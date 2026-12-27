using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → Paint.NET (PDN).</summary>
public sealed class CalToPdnLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to Paint.NET (PDN)";
}
