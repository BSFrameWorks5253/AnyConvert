using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for FBX → 3MF.</summary>
public sealed class FbxToThreemfLogic : ConversionPairLogicBase
{
    public override string From => "fbx";
    public override string To => "3mf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "FBX to 3MF";
}
