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

using System.Collections.Generic;
using System.Linq;
using OpenRA.Graphics;
using OpenRA.Traits;

namespace OpenRA.Mods.Common.Traits.Render
{
	[Desc("Shows spectators the icon and build progress of what this production building is making.")]
	public class WithProductionIconDecorationInfo : WithDecorationBaseInfo
	{
		public override object Create(ActorInitializer init) { return new WithProductionIconDecoration(init.Self, this); }
	}

	public class WithProductionIconDecoration : WithDecorationBase<WithProductionIconDecorationInfo>
	{
		const string ClockImage = "clock";
		const string ClockSequence = "idle";
		const string ClockPalette = "chrome";
		const int IconSpacing = 2;

		readonly Dictionary<string, Sprite> icons = new();
		readonly ISpriteSequence clock;
		Production[] producers;
		HashSet<string> produces;

		public WithProductionIconDecoration(Actor self, WithProductionIconDecorationInfo info)
			: base(self, info)
		{
			clock = self.World.Map.Sequences.GetSequence(ClockImage, ClockSequence);
		}

		protected override void Created(Actor self)
		{
			base.Created(self);
			producers = self.TraitsImplementing<Production>().ToArray();
			produces = producers.SelectMany(p => p.Info.Produces).ToHashSet();
		}

		protected override bool ShouldRender(Actor self)
		{
			return (self.World.LocalPlayer == null || self.World.LocalPlayer.Spectating) && !self.World.FogObscures(self);
		}

		protected override IEnumerable<IRenderable> RenderDecoration(Actor self, WorldRenderer wr, int2 screenPos)
		{
			if (producers.Length == 0)
				return Enumerable.Empty<IRenderable>();

			var current = self.TraitsImplementing<ProductionQueue>()
				.Concat(self.Owner.PlayerActor.TraitsImplementing<ProductionQueue>())
				.Where(q => produces.Contains(q.Info.Type))
				.Select(q => q.AllQueued().Where(i => i.Started).MinByOrDefault(i => i.RemainingTime))
				.Where(i => i != null)
				.ToList();

			if (current.Count == 0)
				return Enumerable.Empty<IRenderable>();

			var renderables = new List<IRenderable>();
			var sprites = current.Select(item => (Item: item, Sprite: Icon(self, item.Item))).ToList();
			var x = screenPos.X - (sprites.Sum(s => (int)s.Sprite.Size.X) + IconSpacing * (sprites.Count - 1)) / 2;
			foreach (var (item, sprite) in sprites)
			{
				var center = new int2(x + (int)sprite.Size.X / 2, screenPos.Y);
				var buildable = self.World.Map.Rules.Actors[item.Item].TraitInfo<BuildableInfo>();
				var palette = wr.Palette(buildable.IconPaletteIsPlayerPalette ? buildable.IconPalette + self.Owner.InternalName : buildable.IconPalette);
				renderables.Add(new UISpriteRenderable(sprite, self.CenterPosition, center - (0.5f * sprite.Size.XY).ToInt2(), 0, palette));

				var frame = item.TotalTime > 0 ? (item.TotalTime - item.RemainingTime) * (clock.Length - 1) / item.TotalTime : clock.Length - 1;
				var sweep = clock.GetSprite(frame);
				renderables.Add(new UISpriteRenderable(sweep, self.CenterPosition, center - (0.5f * sweep.Size.XY).ToInt2(), 0, wr.Palette(ClockPalette)));
				x += (int)sprite.Size.X + IconSpacing;
			}

			return renderables;
		}

		Sprite Icon(Actor self, string actorName)
		{
			if (icons.TryGetValue(actorName, out var sprite))
				return sprite;

			var actor = self.World.Map.Rules.Actors[actorName];
			var animation = new Animation(self.World, actor.TraitInfo<RenderSpritesInfo>().GetImage(actor, producers[0].Faction));
			animation.Play(actor.TraitInfo<BuildableInfo>().Icon);
			icons[actorName] = animation.Image;
			return animation.Image;
		}
	}
}
