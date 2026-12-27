using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → AMR.</summary>
public sealed class TakToAmrLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to AMR";
}
