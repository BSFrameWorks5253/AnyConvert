using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → XPM.</summary>
public sealed class PsbToXpmLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to XPM";
}
