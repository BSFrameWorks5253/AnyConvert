using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → WEBA.</summary>
public sealed class W64ToWebaLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to WEBA";
}
