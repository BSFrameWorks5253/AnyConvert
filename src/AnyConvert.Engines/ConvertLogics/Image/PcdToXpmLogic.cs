using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → XPM.</summary>
public sealed class PcdToXpmLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to XPM";
}
