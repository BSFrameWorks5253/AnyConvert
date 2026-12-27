using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → PSD.</summary>
public sealed class PamToPsdLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to PSD";
}
