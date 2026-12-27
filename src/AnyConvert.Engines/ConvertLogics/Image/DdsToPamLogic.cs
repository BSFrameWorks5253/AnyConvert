using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → PAM.</summary>
public sealed class DdsToPamLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to PAM";
}
