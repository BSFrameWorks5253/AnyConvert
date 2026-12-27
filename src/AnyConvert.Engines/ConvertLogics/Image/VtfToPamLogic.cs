using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Valve Texture (VTF) → PAM.</summary>
public sealed class VtfToPamLogic : ConversionPairLogicBase
{
    public override string From => "vtf";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Valve Texture (VTF) to PAM";
}
