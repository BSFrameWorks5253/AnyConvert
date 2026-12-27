using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → HEIC.</summary>
public sealed class VtfToHeicLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to HEIC";
}
