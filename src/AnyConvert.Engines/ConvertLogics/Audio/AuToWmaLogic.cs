using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → WMA.</summary>
public sealed class AuToWmaLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to WMA";
}
