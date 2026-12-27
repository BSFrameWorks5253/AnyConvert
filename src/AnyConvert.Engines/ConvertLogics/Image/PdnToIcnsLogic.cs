using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → ICNS.</summary>
public sealed class PdnToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to ICNS";
}
