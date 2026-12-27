using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → Valve Texture (VTF).</summary>
public sealed class PfmToVtfLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to Valve Texture (VTF)";
}
