using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPT → OTP.</summary>
public sealed class PptToOtpLogic : ConversionPairLogicBase
{
    public override string From => "ppt";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPT to OTP";
}
