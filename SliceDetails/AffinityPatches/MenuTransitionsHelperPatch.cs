using SiraUtil.Affinity;
using SliceDetails.UI;

namespace SliceDetails.AffinityPatches;

internal class MenuTransitionsHelperPatch : IAffinity
{
	private readonly PauseUIController pauseUIController;

	public MenuTransitionsHelperPatch(PauseUIController pauseUIController)
	{
		this.pauseUIController = pauseUIController;
	}

	// The modal can't be closed anymore once the scene is being deactivated
	[AffinityPrefix]
	[AffinityPatch(typeof(MenuTransitionsHelper), nameof(MenuTransitionsHelper.HandleMainGameSceneDidFinish))]
	internal void Prefix() 
	{
		if (Plugin.Settings.ShowInPauseMenu) pauseUIController.CloseModal();
	}

	[AffinityPostfix]
	[AffinityPatch(typeof(MenuTransitionsHelper), nameof(MenuTransitionsHelper.HandleMainGameSceneDidFinish))]
	internal void Postfix() 
	{
		if (Plugin.Settings.ShowInPauseMenu) pauseUIController.CleanUp();
	}
}