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

using OpenRA.Mods.Common.LoadScreens;
using OpenRA.Traits;

namespace OpenRA.Mods.Common.Traits
{
	[Desc("Actors owned by the player in the Launch.DevBot slot take no damage, so a bot under development can't be killed.")]
	public class DevBotInvulnerableInfo : TraitInfo
	{
		public override object Create(ActorInitializer init) { return new DevBotInvulnerable(init.Self); }
	}

	public class DevBotInvulnerable : IDamageModifier
	{
		readonly Actor self;

		public DevBotInvulnerable(Actor self)
		{
			this.self = self;
		}

		int IDamageModifier.GetDamageModifier(Actor attacker, Damage damage)
		{
			var devBot = Game.ModData.LoadScreen is BlankLoadScreen { Launch: var launch } && !string.IsNullOrEmpty(launch.DevBot) && launch.DevBot == self.Owner.InternalName;
			return devBot ? 0 : 100;
		}
	}
}
