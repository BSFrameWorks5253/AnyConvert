using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTM → OTP.</summary>
public sealed class PptmToOtpLogic : ConversionPairLogicBase
{
    public override string From => "pptm";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTM to OTP";
}
