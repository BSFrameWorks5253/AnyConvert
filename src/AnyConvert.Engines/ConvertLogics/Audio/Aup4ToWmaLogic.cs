using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → WMA.</summary>
public sealed class Aup4ToWmaLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to WMA";
}
