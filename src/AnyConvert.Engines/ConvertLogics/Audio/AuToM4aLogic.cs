using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → M4A.</summary>
public sealed class AuToM4aLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to M4A";
}
