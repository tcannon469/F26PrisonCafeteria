using UnrealBuildTool;

public class PrisonCafeteriaREDUXEditorTarget : TargetRules
{
	public PrisonCafeteriaREDUXEditorTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Editor;
		ExtraModuleNames.Add("PrisonCafeteriaREDUX");
	}
}
