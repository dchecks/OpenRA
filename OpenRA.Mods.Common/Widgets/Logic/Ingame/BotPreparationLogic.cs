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

using System.Linq;
using OpenRA.Mods.Common.Traits;
using OpenRA.Widgets;

namespace OpenRA.Mods.Common.Widgets.Logic
{
	public class BotPreparationLogic : ChromeLogic
	{
		[FluentReference("bot", "seconds")]
		const string BotPreparing = "label-bot-preparation-status";

		[ObjectCreator.UseCtor]
		public BotPreparationLogic(Widget widget, World world)
		{
			widget.IsVisible = () => ExternalBotBridge.PreparingBots(world).Any();
			widget.Get<LabelWidget>("STATUS").GetText = () => string.Join("\n", ExternalBotBridge.PreparingBots(world)
				.Select(b => FluentProvider.GetMessage(BotPreparing, "bot", FluentProvider.GetMessage(b.Name), "seconds", b.Seconds)));
		}
	}
}
