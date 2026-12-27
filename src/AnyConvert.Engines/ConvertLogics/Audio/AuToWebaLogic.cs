using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → WEBA.</summary>
public sealed class AuToWebaLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to WEBA";
}
