using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STEP → PLY.</summary>
public sealed class StepToPlyLogic : ConversionPairLogicBase
{
    public override string From => "step";
    public override string To => "ply";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STEP to PLY";
}
