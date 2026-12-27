using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → XPM.</summary>
public sealed class MiffToXpmLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to XPM";
}
