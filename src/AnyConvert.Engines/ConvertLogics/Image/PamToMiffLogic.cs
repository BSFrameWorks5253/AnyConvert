using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → MIFF.</summary>
public sealed class PamToMiffLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to MIFF";
}
