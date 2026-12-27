using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → TTA.</summary>
public sealed class QtaToTtaLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to TTA";
}
