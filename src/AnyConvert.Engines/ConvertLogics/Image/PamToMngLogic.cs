using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → MNG.</summary>
public sealed class PamToMngLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to MNG";
}
