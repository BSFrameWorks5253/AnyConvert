using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → TIFF.</summary>
public sealed class PdnToTiffLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to TIFF";
}
