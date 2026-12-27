using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → PSB.</summary>
public sealed class PamToPsbLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to PSB";
}
