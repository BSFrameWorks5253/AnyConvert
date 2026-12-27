using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → AMR.</summary>
public sealed class DsfToAmrLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to AMR";
}
