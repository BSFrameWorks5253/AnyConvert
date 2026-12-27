using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → CUR.</summary>
public sealed class MiffToCurLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to CUR";
}
