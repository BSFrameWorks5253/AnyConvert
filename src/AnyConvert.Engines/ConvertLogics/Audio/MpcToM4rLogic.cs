using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → M4R.</summary>
public sealed class MpcToM4rLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to M4R";
}
