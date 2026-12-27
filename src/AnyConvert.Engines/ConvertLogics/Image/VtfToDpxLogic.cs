using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → DPX.</summary>
public sealed class VtfToDpxLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to DPX";
}
