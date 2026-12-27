using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Windows program icon (EXE, DLL) → PAM.</summary>
public sealed class ExeToPamLogic : ConversionPairLogicBase
{
    public override string From => "exe";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Windows program icon (EXE, DLL) to PAM";
}
