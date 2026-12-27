using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → TTA.</summary>
public sealed class Aup4ToTtaLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to TTA";
}
