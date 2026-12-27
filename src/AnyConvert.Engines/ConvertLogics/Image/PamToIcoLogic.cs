using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → ICO.</summary>
public sealed class PamToIcoLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to ICO";
}
