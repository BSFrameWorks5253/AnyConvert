using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → SGI.</summary>
public sealed class PamToSgiLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to SGI";
}
