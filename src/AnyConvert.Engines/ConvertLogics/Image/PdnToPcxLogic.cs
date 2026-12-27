using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → PCX.</summary>
public sealed class PdnToPcxLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to PCX";
}
