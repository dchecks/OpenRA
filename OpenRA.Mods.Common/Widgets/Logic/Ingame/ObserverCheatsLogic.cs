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

using System;
using OpenRA.Mods.Common.Traits;
using OpenRA.Network;
using OpenRA.Widgets;

namespace OpenRA.Mods.Common.Widgets.Logic
{
	public class ObserverCheatsLogic : ChromeLogic
	{
		readonly World world;

		[ObjectCreator.UseCtor]
		public ObserverCheatsLogic(Widget widget, World world, OrderManager orderManager)
		{
			this.world = world;

			var replayBar = widget.Parent.Get("REPLAY_PLAYER");
			if (!replayBar.Visible)
				widget.Bounds.Y = replayBar.Bounds.Y;

			widget.IsVisible = () => CanCheatFor(world.RenderPlayer, orderManager);

			BindToggle(widget, "BUTTON_INVINCIBLE", "DevInvincible", dev => dev.Invincible);
			BindToggle(widget, "BUTTON_FAST_BUILD", "DevFastBuild", dev => dev.FastBuild);
			BindToggle(widget, "BUTTON_FAST_CHARGE", "DevFastCharge", dev => dev.FastCharge);
			BindToggle(widget, "BUTTON_UNLIMITED_POWER", "DevUnlimitedPower", dev => dev.UnlimitedPower);
			BindToggle(widget, "BUTTON_BUILD_ANYWHERE", "DevBuildAnywhere", dev => dev.BuildAnywhere);
			BindToggle(widget, "BUTTON_ALL_TECH", "DevEnableTech", dev => dev.AllTech);
			widget.Get<ButtonWidget>("BUTTON_GIVE_CASH").OnClick = () => IssueOrder("DevGiveCash");
		}

		static bool CanCheatFor(Player player, OrderManager orderManager)
		{
			if (player == null || !player.PlayerActor.Trait<DeveloperMode>().Enabled)
				return false;

			var client = orderManager.LobbyInfo.ClientWithIndex(player.ClientIndex);
			return client?.Bot != null && client.BotControllerClientIndex == orderManager.Connection.LocalClientId;
		}

		void BindToggle(Widget widget, string button, string order, Func<DeveloperMode, bool> isOn)
		{
			var toggle = widget.Get<ButtonWidget>(button);
			toggle.IsHighlighted = () => isOn(world.RenderPlayer.PlayerActor.Trait<DeveloperMode>());
			toggle.OnClick = () => IssueOrder(order);
		}

		void IssueOrder(string order)
		{
			world.IssueOrder(new Order(order, world.RenderPlayer.PlayerActor, false));
		}
	}
}
