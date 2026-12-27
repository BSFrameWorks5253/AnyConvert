using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → Valve Texture (VTF).</summary>
public sealed class HgtToVtfLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to Valve Texture (VTF)";
}
