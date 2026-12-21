// <copyright file="EntityConverter.Cow.cs" company="BitcoderCZ">
// Copyright (c) BitcoderCZ. All rights reserved.
// </copyright>

using MCeToJava.Models.MCE;
using SharpNBT;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MCeToJava.Entities;

internal static partial class EntityConverter
{
	private static class Cow
	{
		public static void Convert(Entity entity, CompoundTag tag)
		{
			if (entity.Name is not ("genoa:wooly_cow" or "genoa:umbra_cow" or "genoa:moo_bloom" or "genoa:moolip"))
			{
				return;
			}

			bool isSheared = false;
			if (entity.ExtraData is not null && entity.ExtraData.TryGetValue("is_sheared", out JsonNode? isShearedNode))
			{
				var valueKind = isShearedNode.GetValueKind();
				if (valueKind is JsonValueKind.True || valueKind is JsonValueKind.False)
				{
					isSheared = isShearedNode.GetValue<bool>();
				}
				else if (valueKind is JsonValueKind.Number)
				{
					isSheared = isShearedNode.GetValue<float>() is not 0f;
				}
			}

			tag.Add(new ByteTag("Sheared", isSheared));
		}
	}
}
