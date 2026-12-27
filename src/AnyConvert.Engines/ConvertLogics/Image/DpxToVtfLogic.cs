using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → Valve Texture (VTF).</summary>
public sealed class DpxToVtfLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to Valve Texture (VTF)";
}
