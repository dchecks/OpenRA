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

namespace OpenRA.Mods.Common.Widgets
{
	public sealed class LoadingArt
	{
		const string ArtFolder = "loading-screens";

		static int? currentSeed;
		static LoadingArt current;

		readonly Sheet sheet;
		readonly Sprite sprite;

		LoadingArt(string file)
		{
			Png png;
			using (var stream = File.OpenRead(file))
				png = new Png(stream);

			sheet = new Sheet(SheetType.BGRA, new Size(Exts.NextPowerOf2(png.Width), Exts.NextPowerOf2(png.Height)));
			sprite = new Sprite(sheet, new Rectangle(0, 0, png.Width, png.Height), TextureChannel.RGBA);
			OpenRA.Graphics.Util.FastCopyIntoSprite(sprite, png);
			sheet.ReleaseBuffer();
			Log.Write("debug", $"Loading art {file} {png.Width}x{png.Height}");
		}

		public static LoadingArt ForGame(int seed)
		{
			if (currentSeed == seed)
				return current;

			Release();
			currentSeed = seed;
			var folder = Path.Combine(Platform.SupportDir, ArtFolder);
			var files = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.png") : Array.Empty<string>();
			if (files.Length == 0)
			{
				Log.Write("debug", $"No loading art in {folder}");
				return null;
			}

			Array.Sort(files, StringComparer.Ordinal);
			current = new LoadingArt(files[(seed & int.MaxValue) % files.Length]);
			return current;
		}

		public static void Release()
		{
			current?.sheet.Dispose();
			current = null;
			currentSeed = null;
		}

		public void Draw(Rectangle bounds)
		{
			var location = new float2(bounds.X + (bounds.Width - sprite.Bounds.Width) / 2, bounds.Y + (bounds.Height - sprite.Bounds.Height) / 2);
			Game.Renderer.RgbaSpriteRenderer.DrawSprite(sprite, location);
		}
	}
}
