// <copyright file="EntityConverter.Wolf.cs" company="BitcoderCZ">
// Copyright (c) BitcoderCZ. All rights reserved.
// </copyright>

using MCeToJava.Models.MCE;
using SharpNBT;

namespace MCeToJava.Entities;

internal static partial class EntityConverter
{
	private static class Wolf
	{
		public static void Convert(Entity entity, CompoundTag tag)
		{
			// only skeleton wolf exists in earth
			if (entity.Name is "genoa:skeleton_wolf")
			{
				tag["Health"] = new FloatTag("Health", 10f);
			}

			tag.Add(new ByteTag("CollarColor", (byte)14));
			tag.Add(new StringTag("variant", "minecraft:pale"));
		}
	}
}