using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → Paint.NET (PDN).</summary>
public sealed class FitsToPdnLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to Paint.NET (PDN)";
}
