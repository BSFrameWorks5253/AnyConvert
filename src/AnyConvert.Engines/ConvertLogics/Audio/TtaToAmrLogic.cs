using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → AMR.</summary>
public sealed class TtaToAmrLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to AMR";
}
