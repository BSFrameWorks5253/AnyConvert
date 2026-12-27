using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → XPM.</summary>
public sealed class ApngToXpmLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to XPM";
}
