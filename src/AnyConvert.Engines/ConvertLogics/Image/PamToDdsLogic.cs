using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → DDS.</summary>
public sealed class PamToDdsLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to DDS";
}
