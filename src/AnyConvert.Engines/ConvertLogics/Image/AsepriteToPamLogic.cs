using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → PAM.</summary>
public sealed class AsepriteToPamLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to PAM";
}
