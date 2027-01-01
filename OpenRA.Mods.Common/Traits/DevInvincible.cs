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

using OpenRA.Traits;

namespace OpenRA.Mods.Common.Traits
{
	[Desc("Takes no damage while the owner's invincible cheat is on.")]
	public class DevInvincibleInfo : TraitInfo
	{
		public override object Create(ActorInitializer init) { return new DevInvincible(init.Self); }
	}

	public class DevInvincible : IDamageModifier
	{
		readonly Actor self;

		public DevInvincible(Actor self)
		{
			this.self = self;
		}

		int IDamageModifier.GetDamageModifier(Actor attacker, Damage damage)
		{
			return self.Owner.PlayerActor.Trait<DeveloperMode>().Invincible ? 0 : 100;
		}
	}
}
