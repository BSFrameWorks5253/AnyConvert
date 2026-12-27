using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → PCX.</summary>
public sealed class PamToPcxLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to PCX";
}
