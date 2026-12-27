using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for FODP → OTP.</summary>
public sealed class FodpToOtpLogic : ConversionPairLogicBase
{
    public override string From => "fodp";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "FODP to OTP";
}
