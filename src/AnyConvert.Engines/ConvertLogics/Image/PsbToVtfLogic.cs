using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → Valve Texture (VTF).</summary>
public sealed class PsbToVtfLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to Valve Texture (VTF)";
}
