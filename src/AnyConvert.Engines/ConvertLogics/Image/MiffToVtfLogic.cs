using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → Valve Texture (VTF).</summary>
public sealed class MiffToVtfLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to Valve Texture (VTF)";
}
