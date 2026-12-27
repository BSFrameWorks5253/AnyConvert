using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → XBM.</summary>
public sealed class VtfToXbmLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to XBM";
}
