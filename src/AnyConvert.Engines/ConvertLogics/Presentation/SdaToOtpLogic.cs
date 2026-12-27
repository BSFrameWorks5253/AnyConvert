using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for SDA → OTP.</summary>
public sealed class SdaToOtpLogic : ConversionPairLogicBase
{
    public override string From => "sda";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "SDA to OTP";
}
