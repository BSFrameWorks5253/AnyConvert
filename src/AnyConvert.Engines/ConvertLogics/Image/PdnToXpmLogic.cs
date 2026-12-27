using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → XPM.</summary>
public sealed class PdnToXpmLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to XPM";
}
