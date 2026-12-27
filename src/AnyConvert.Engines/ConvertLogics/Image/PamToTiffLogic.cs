using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → TIFF.</summary>
public sealed class PamToTiffLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to TIFF";
}
