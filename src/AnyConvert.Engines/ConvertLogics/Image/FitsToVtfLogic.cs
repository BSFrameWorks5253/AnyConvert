using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → Valve Texture (VTF).</summary>
public sealed class FitsToVtfLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to Valve Texture (VTF)";
}
