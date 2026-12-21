// <copyright file="EntityConverter.Pig.cs" company="BitcoderCZ">
// Copyright (c) BitcoderCZ. All rights reserved.
// </copyright>

using MCeToJava.Models.MCE;
using SharpNBT;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MCeToJava.Entities;

internal static partial class EntityConverter
{
	private static class Pig
	{
		public static void Convert(Entity entity, CompoundTag tag)
		{
			tag.Add(new ByteTag("Saddle", false)); // TODO?

			if (entity.Name is "genoa:dried_mud_pig")
			{
				tag.Add(new ByteTag("Dried", true));
			}
			else if (entity.Name is "genoa:mud_pig")
			{
				bool isDried = false;
				if (entity.ExtraData is not null)
				{
					if (entity.ExtraData.TryGetValue("is_muddy", out JsonNode? isMuddyNode) || entity.ExtraData.TryGetValue("muddy", out isMuddyNode))
					{
						var valueKind = isMuddyNode.GetValueKind();
						if (valueKind is JsonValueKind.True || valueKind is JsonValueKind.False)
						{
							isDried = !isMuddyNode.GetValue<bool>();
						}
						else if (valueKind is JsonValueKind.Number)
						{
							isDried = isMuddyNode.GetValue<float>() is 0f;
						}
					}
					else if (entity.ExtraData.TryGetValue("is_dried", out JsonNode? isDriedNode) || entity.ExtraData.TryGetValue("dried", out isDriedNode))
					{
						var valueKind = isDriedNode.GetValueKind();
						if (valueKind is JsonValueKind.True || valueKind is JsonValueKind.False)
						{
							isDried = isDriedNode.GetValue<bool>();
						}
						else if (valueKind is JsonValueKind.Number)
						{
							isDried = isDriedNode.GetValue<float>() is not 0f;
						}
					}
				}

				tag.Add(new ByteTag("Dried", isDried));
			}
		}
	}
}