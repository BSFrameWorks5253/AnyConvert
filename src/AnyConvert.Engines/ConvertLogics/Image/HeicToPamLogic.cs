using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → PAM.</summary>
public sealed class HeicToPamLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to PAM";
}
