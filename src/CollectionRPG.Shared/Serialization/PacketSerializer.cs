using System;
using System.Buffers;
using MessagePack;

namespace CollectionRPG.Shared.Serialization
{
    /// <summary>
    /// Packet wire format: [4 bytes: total packet length][2 bytes: PacketId][N bytes: MessagePack payload]
    /// Total packet length includes the 2-byte PacketId and the N-byte payload (does NOT include the 4-byte length prefix itself).
    /// </summary>
    public static class PacketSerializer
    {
        public const int LengthPrefixSize = 4;
        public const int PacketIdSize = 2;
        public const int HeaderSize = LengthPrefixSize + PacketIdSize;

        public static byte[] Serialize<T>(PacketId packetId, T packet)
        {
            byte[] payload = MessagePackSerializer.Serialize(packet);
            int totalLength = PacketIdSize + payload.Length;

            byte[] buffer = new byte[LengthPrefixSize + totalLength];

            // Write length prefix (big-endian)
            buffer[0] = (byte)(totalLength >> 24);
            buffer[1] = (byte)(totalLength >> 16);
            buffer[2] = (byte)(totalLength >> 8);
            buffer[3] = (byte)totalLength;

            // Write packet ID (big-endian)
            ushort id = (ushort)packetId;
            buffer[4] = (byte)(id >> 8);
            buffer[5] = (byte)id;

            // Write payload
            Buffer.BlockCopy(payload, 0, buffer, HeaderSize, payload.Length);

            return buffer;
        }

        public static T Deserialize<T>(byte[] payload)
        {
            return MessagePackSerializer.Deserialize<T>(payload);
        }

        public static PacketId ReadPacketId(byte[] buffer, int offset)
        {
            ushort id = (ushort)((buffer[offset] << 8) | buffer[offset + 1]);
            return (PacketId)id;
        }

        public static int ReadLength(byte[] buffer, int offset)
        {
            return (buffer[offset] << 24)
                 | (buffer[offset + 1] << 16)
                 | (buffer[offset + 2] << 8)
                 | buffer[offset + 3];
        }
    }
}
