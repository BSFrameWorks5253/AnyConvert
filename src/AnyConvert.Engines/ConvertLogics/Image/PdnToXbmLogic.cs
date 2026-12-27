using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → XBM.</summary>
public sealed class PdnToXbmLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to XBM";
}
