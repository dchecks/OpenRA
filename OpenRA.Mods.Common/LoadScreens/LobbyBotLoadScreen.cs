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

using OpenRA.Graphics;
using OpenRA.Mods.Common.Traits;
using OpenRA.Mods.Common.Widgets;
using OpenRA.Primitives;
using OpenRA.Widgets;

namespace OpenRA.Mods.Common.LoadScreens
{
	public sealed class LobbyBotLoadScreen : LogoStripeLoadScreen
	{
		[FluentReference]
		const string Title = "label-bot-preparation-title";

		[FluentReference]
		const string LoadingMap = "label-bot-preparation-loading-map";

		public override void DisplayInner(Renderer r, Sheet s, int density)
		{
			var lobby = Game.OrderManager?.LobbyInfo;
			if (lobby == null || !ExternalBotBridge.HasLobbyBots(lobby, ModData))
			{
				base.DisplayInner(r, s, density);
				return;
			}

			LoadingArt.ForGame(lobby.GlobalSettings.RandomSeed)?.Draw(new Rectangle(0, 0, r.Resolution.Width, r.Resolution.Height));
			if (r.Fonts == null)
				return;

			DrawStatus(r.Fonts["BigBold"], FluentProvider.GetMessage(Title), r.Resolution, 85, 30);
			DrawStatus(r.Fonts["Bold"], FluentProvider.GetMessage(LoadingMap), r.Resolution, 45, 25);
		}

		static void DrawStatus(SpriteFont font, string text, Size resolution, int fromBottom, int height)
		{
			var size = font.Measure(text);
			var location = new float2(resolution.Width - size.X - 20, resolution.Height - fromBottom + (height - size.Y) / 2);
			font.DrawTextWithContrast(text, location, ChromeMetrics.Get<Color>("TextColor"), ChromeMetrics.Get<Color>("TextContrastColorDark"),
				ChromeMetrics.Get<Color>("TextContrastColorLight"), ChromeMetrics.Get<int>("TextContrastRadius"));
		}
	}
}
