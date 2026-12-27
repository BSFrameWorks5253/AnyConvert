using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → Valve Texture (VTF).</summary>
public sealed class WbmpToVtfLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to Valve Texture (VTF)";
}
