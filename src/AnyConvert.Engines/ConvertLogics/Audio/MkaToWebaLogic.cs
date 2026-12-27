using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → WEBA.</summary>
public sealed class MkaToWebaLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to WEBA";
}
