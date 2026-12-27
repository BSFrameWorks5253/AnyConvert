using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → Valve Texture (VTF).</summary>
public sealed class PamToVtfLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to Valve Texture (VTF)";
}
