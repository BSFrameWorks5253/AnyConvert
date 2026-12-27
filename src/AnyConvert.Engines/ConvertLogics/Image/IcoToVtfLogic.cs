using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → Valve Texture (VTF).</summary>
public sealed class IcoToVtfLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to Valve Texture (VTF)";
}
