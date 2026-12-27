using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → PAM.</summary>
public sealed class PcdToPamLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to PAM";
}
