using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → Valve Texture (VTF).</summary>
public sealed class XbmToVtfLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to Valve Texture (VTF)";
}
