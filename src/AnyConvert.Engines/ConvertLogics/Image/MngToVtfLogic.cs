using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → Valve Texture (VTF).</summary>
public sealed class MngToVtfLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to Valve Texture (VTF)";
}
