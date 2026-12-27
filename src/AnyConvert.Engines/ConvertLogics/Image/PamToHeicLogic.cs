using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → HEIC.</summary>
public sealed class PamToHeicLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to HEIC";
}
