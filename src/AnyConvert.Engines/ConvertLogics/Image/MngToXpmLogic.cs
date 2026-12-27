using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → XPM.</summary>
public sealed class MngToXpmLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to XPM";
}
