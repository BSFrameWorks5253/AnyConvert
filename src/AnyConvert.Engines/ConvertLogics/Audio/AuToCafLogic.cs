using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → CAF.</summary>
public sealed class AuToCafLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to CAF";
}
