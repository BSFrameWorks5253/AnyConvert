using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → Valve Texture (VTF).</summary>
public sealed class XpmToVtfLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to Valve Texture (VTF)";
}
