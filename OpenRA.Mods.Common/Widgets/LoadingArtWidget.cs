#region Copyright & License Information
/*
 * Copyright (c) The OpenRA Developers and Contributors
 * This file is part of OpenRA, which is free software. It is made
 * available to you under the terms of the GNU General Public License
 * as published by the Free Software Foundation, either version 3 of
 * the License, or (at your option) any later version. For more
 * information, see COPYING.
 */
#endregion

using OpenRA.Widgets;

namespace OpenRA.Mods.Common.Widgets
{
	public class LoadingArtWidget : Widget
	{
		readonly World world;

		[ObjectCreator.UseCtor]
		public LoadingArtWidget(World world)
		{
			this.world = world;
		}

		public override void Draw()
		{
			LoadingArt.ForGame(world.LobbyInfo.GlobalSettings.RandomSeed)?.Draw(RenderBounds);
		}

		public override void Removed()
		{
			base.Removed();
			LoadingArt.Release();
		}
	}
}
