using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for OTP → ODP.</summary>
public sealed class OtpToOdpLogic : ConversionPairLogicBase
{
    public override string From => "otp";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "OTP to ODP";
}
