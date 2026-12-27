using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → TTA.</summary>
public sealed class DffToTtaLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to TTA";
}
