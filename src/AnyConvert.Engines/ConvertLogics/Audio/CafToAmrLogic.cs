using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → AMR.</summary>
public sealed class CafToAmrLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to AMR";
}
