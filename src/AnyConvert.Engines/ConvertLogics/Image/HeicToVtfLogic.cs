using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → Valve Texture (VTF).</summary>
public sealed class HeicToVtfLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to Valve Texture (VTF)";
}
