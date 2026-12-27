using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → Valve Texture (VTF).</summary>
public sealed class PcxToVtfLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to Valve Texture (VTF)";
}
