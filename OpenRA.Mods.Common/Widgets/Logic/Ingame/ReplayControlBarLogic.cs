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
using System.Collections.Generic;
using System.Linq;
using OpenRA.Network;
using OpenRA.Widgets;

namespace OpenRA.Mods.Common.Widgets.Logic
{
	public class ReplayControlBarLogic : ChromeLogic
	{
		enum PlaybackSpeed { Regular, Slow, Fast, Maximum }

		readonly Dictionary<PlaybackSpeed, float> multipliers = new()
		{
			{ PlaybackSpeed.Regular, 1 },
			{ PlaybackSpeed.Slow, 2 },
			{ PlaybackSpeed.Fast, 0.5f },
			{ PlaybackSpeed.Maximum, 0.001f },
		};

		[ObjectCreator.UseCtor]
		public ReplayControlBarLogic(Widget widget, World world, OrderManager orderManager)
		{
			if (world.IsReplay)
			{
				var connection = (ReplayConnection)orderManager.Connection;
				var replayNetTicks = connection.TickCount;
				var originalTimestep = world.Timestep;

				// Disable controls once the replay reaches the end.
				SetupControls(widget,
					() => orderManager.NetFrameNumber >= replayNetTicks,
					() => world.ReplayTimestep == 0,
					() => world.ReplayTimestep = 0,
					multiplier => world.ReplayTimestep = (int)Math.Ceiling(originalTimestep * multiplier),
					multiplier =>
					{
						if (world.ReplayTimestep != 0)
							world.ReplayTimestep = (int)Math.Ceiling(originalTimestep * multiplier);
					});
			}
			else if (IsBotsOnlySpectatedGame(world, orderManager))
			{
				SetupControls(widget,
					() => world.IsGameOver,
					() => world.Paused,
					() => world.SetPauseState(true),
					_ => world.SetPauseState(false),
					world.SetSpeedMultiplier);
			}
		}

		static bool IsBotsOnlySpectatedGame(World world, OrderManager orderManager)
		{
			return world.LocalPlayer == null
				&& world.Players.All(p => !p.Playable || p.IsBot)
				&& orderManager.LobbyInfo.Clients.Count(c => c.Bot == null) == 1;
		}

		void SetupControls(Widget widget, Func<bool> isDisabled, Func<bool> isPaused, Action pause, Action<float> play, Action<float> changeSpeed)
		{
			var container = widget.Get("REPLAY_PLAYER");
			var background = widget.Parent.GetOrNull("OBSERVER_CONTROL_BG");
			if (background != null)
				background.Bounds.Height += container.Bounds.Height;

			container.Visible = true;
			var speed = PlaybackSpeed.Regular;

			var pauseButton = widget.Get<ButtonWidget>("BUTTON_PAUSE");
			pauseButton.IsVisible = () => !isPaused() && !isDisabled();
			pauseButton.OnClick = pause;

			var playButton = widget.Get<ButtonWidget>("BUTTON_PLAY");
			playButton.IsVisible = () => isPaused() || isDisabled();
			playButton.OnClick = () => play(multipliers[speed]);
			playButton.IsDisabled = isDisabled;

			void SetupSpeedButton(string name, PlaybackSpeed buttonSpeed)
			{
				var button = widget.Get<ButtonWidget>(name);
				button.IsHighlighted = () => speed == buttonSpeed;
				button.IsDisabled = isDisabled;
				button.OnClick = () =>
				{
					speed = buttonSpeed;
					changeSpeed(multipliers[speed]);
				};
			}

			SetupSpeedButton("BUTTON_SLOW", PlaybackSpeed.Slow);
			SetupSpeedButton("BUTTON_REGULAR", PlaybackSpeed.Regular);
			SetupSpeedButton("BUTTON_FAST", PlaybackSpeed.Fast);
			SetupSpeedButton("BUTTON_MAXIMUM", PlaybackSpeed.Maximum);
		}
	}
}
