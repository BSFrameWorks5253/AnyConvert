using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → AMR.</summary>
public sealed class DtsToAmrLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to AMR";
}
