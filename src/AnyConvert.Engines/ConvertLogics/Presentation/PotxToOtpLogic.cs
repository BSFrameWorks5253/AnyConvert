using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for POTX → OTP.</summary>
public sealed class PotxToOtpLogic : ConversionPairLogicBase
{
    public override string From => "potx";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "POTX to OTP";
}
