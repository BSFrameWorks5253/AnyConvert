using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → PAM.</summary>
public sealed class PsdToPamLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to PAM";
}
