using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → Paint.NET (PDN).</summary>
public sealed class HdrToPdnLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to Paint.NET (PDN)";
}
