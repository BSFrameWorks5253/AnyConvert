using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → Paint.NET (PDN).</summary>
public sealed class PpmToPdnLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to Paint.NET (PDN)";
}
