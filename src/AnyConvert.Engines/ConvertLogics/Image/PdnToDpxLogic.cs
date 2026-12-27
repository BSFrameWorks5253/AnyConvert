using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → DPX.</summary>
public sealed class PdnToDpxLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to DPX";
}
