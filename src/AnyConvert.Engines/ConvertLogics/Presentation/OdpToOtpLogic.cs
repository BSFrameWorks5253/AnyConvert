using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for ODP → OTP.</summary>
public sealed class OdpToOtpLogic : ConversionPairLogicBase
{
    public override string From => "odp";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "ODP to OTP";
}
