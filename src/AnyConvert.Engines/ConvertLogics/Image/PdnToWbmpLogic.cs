using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → WBMP.</summary>
public sealed class PdnToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to WBMP";
}
