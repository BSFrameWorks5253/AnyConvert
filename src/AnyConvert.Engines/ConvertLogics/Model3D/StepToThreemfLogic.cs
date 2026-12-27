using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STEP → 3MF.</summary>
public sealed class StepToThreemfLogic : ConversionPairLogicBase
{
    public override string From => "step";
    public override string To => "3mf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STEP to 3MF";
}
