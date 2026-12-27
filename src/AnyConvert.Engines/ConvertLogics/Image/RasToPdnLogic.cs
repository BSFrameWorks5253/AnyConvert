using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → Paint.NET (PDN).</summary>
public sealed class RasToPdnLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to Paint.NET (PDN)";
}
