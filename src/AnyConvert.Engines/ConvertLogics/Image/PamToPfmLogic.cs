using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → PFM.</summary>
public sealed class PamToPfmLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to PFM";
}
