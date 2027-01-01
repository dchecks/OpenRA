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
using System.IO;
using OpenRA.FileFormats;
using OpenRA.Graphics;
using OpenRA.Primitives;
using OpenRA.Widgets;

namespace OpenRA.Mods.Common.Widgets
{
	public class LoadingArtWidget : Widget
	{
		const string ArtFolder = "loading-screens";

		Sheet sheet;
		Sprite art;

		public override void Initialize(WidgetArgs args)
		{
			base.Initialize(args);

			var folder = Path.Combine(Platform.SupportDir, ArtFolder);
			var files = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.png") : Array.Empty<string>();
			if (files.Length == 0)
			{
				Log.Write("debug", $"No loading art in {folder}");
				return;
			}

			var file = files.Random(Game.CosmeticRandom);
			Png png;
			using (var stream = File.OpenRead(file))
				png = new Png(stream);

			sheet = new Sheet(SheetType.BGRA, new Size(Exts.NextPowerOf2(png.Width), Exts.NextPowerOf2(png.Height)));
			art = new Sprite(sheet, new Rectangle(0, 0, png.Width, png.Height), TextureChannel.RGBA);
			OpenRA.Graphics.Util.FastCopyIntoSprite(art, png);
			sheet.ReleaseBuffer();
			Log.Write("debug", $"Loading art {file} {png.Width}x{png.Height}");
		}

		public override void Draw()
		{
			if (art == null)
				return;

			var scale = Math.Min((float)Bounds.Width / art.Bounds.Width, (float)Bounds.Height / art.Bounds.Height);
			var location = new float2(
				RenderOrigin.X + (Bounds.Width - art.Bounds.Width * scale) / 2,
				RenderOrigin.Y + (Bounds.Height - art.Bounds.Height * scale) / 2);
			Game.Renderer.RgbaSpriteRenderer.DrawSprite(art, location, scale);
		}

		public override void Removed()
		{
			base.Removed();
			sheet?.Dispose();
		}
	}
}
