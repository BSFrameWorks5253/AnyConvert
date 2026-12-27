using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → Valve Texture (VTF).</summary>
public sealed class PdnToVtfLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to Valve Texture (VTF)";
}
