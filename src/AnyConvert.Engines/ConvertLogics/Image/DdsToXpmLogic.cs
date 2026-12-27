using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → XPM.</summary>
public sealed class DdsToXpmLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to XPM";
}
