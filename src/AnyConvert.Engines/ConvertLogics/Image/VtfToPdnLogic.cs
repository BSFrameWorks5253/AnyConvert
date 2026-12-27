using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → Paint.NET (PDN).</summary>
public sealed class VtfToPdnLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to Paint.NET (PDN)";
}
