using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → Paint.NET (PDN).</summary>
public sealed class TiffToPdnLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to Paint.NET (PDN)";
}
