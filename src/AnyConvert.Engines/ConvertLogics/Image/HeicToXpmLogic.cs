using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → XPM.</summary>
public sealed class HeicToXpmLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to XPM";
}
