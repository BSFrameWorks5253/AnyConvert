using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for DPS → OTP.</summary>
public sealed class DpsToOtpLogic : ConversionPairLogicBase
{
    public override string From => "dps";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "DPS to OTP";
}
