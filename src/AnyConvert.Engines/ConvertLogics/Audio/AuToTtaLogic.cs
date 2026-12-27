using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → TTA.</summary>
public sealed class AuToTtaLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to TTA";
}
