using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → WMA.</summary>
public sealed class DffToWmaLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to WMA";
}
