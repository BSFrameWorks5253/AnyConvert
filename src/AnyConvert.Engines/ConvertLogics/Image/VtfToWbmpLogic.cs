using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → WBMP.</summary>
public sealed class VtfToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to WBMP";
}
