using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → XPM.</summary>
public sealed class VtfToXpmLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to XPM";
}
