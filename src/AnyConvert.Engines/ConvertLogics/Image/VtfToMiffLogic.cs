using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → MIFF.</summary>
public sealed class VtfToMiffLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to MIFF";
}
