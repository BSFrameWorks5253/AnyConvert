using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → APNG.</summary>
public sealed class VtfToApngLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to APNG";
}
