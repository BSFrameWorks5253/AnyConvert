using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → PCX.</summary>
public sealed class VtfToPcxLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to PCX";
}
