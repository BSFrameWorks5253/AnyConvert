using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → PAM.</summary>
public sealed class QoiToPamLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to PAM";
}
