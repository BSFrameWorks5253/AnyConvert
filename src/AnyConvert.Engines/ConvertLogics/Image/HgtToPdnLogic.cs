using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → Paint.NET (PDN).</summary>
public sealed class HgtToPdnLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to Paint.NET (PDN)";
}
