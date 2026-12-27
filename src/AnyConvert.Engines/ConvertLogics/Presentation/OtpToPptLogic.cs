using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for OTP → PPT.</summary>
public sealed class OtpToPptLogic : ConversionPairLogicBase
{
    public override string From => "otp";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "OTP to PPT";
}
