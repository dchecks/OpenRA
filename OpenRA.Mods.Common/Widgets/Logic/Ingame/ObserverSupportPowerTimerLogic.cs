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
using OpenRA.Widgets;

namespace OpenRA.Mods.Common.Widgets.Logic
{
	public class ObserverSupportPowerTimerLogic : ChromeLogic
	{
		const string StatsPanel = "INGAME_OBSERVERSTATS_BG";
		const int Spacing = 5;

		readonly Widget timer;
		Widget stats;

		[ObjectCreator.UseCtor]
		public ObserverSupportPowerTimerLogic(Widget widget)
		{
			timer = widget;
		}

		public override void Tick()
		{
			stats ??= timer.Parent.GetOrNull(StatsPanel);
			if (stats == null || !stats.IsVisible())
				return;

			var bottom = stats.Children.Where(child => child.IsVisible()).Select(child => child.Bounds.Bottom).DefaultIfEmpty(0).Max();
			timer.Bounds.Y = stats.Bounds.Y + bottom + Spacing;
		}
	}
}
