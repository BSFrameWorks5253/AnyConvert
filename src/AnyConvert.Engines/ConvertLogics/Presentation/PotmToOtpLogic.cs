using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTM → OTP.</summary>
public sealed class PotmToOtpLogic : ConversionPairLogicBase
{
    public override string From => "potm";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTM to OTP";
}
