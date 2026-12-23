namespace WorkerShared
{
    using System.Buffers.Binary;
    using System.Text;

    public struct JobPayload : IRecord
    {
        public long Id;
        public string Source;
        public string Destination;
        public WorkloadFlags Flags;
        public int Format;
        public int MinSize;
        public int MaxSize;

        public JobPayload(long id, string source, string destination, WorkloadFlags flags, int format, int minSize, int maxSize)
        {
            Id = id;
            Source = source;
            Destination = destination;
            Flags = flags;
            Format = format;
            MinSize = minSize;
            MaxSize = maxSize;
        }

        public readonly MessageType Type => MessageType.JobPayload;

        public readonly int Length => 8 + 4 + Encoding.UTF8.GetByteCount(Source) + 4 + Encoding.UTF8.GetByteCount(Destination) + 4 * 4;

        public int Read(ReadOnlySpan<byte> buffer)
        {
            Id = BinaryPrimitives.ReadInt64LittleEndian(buffer);
            int sourceLen = BinaryPrimitives.ReadInt32LittleEndian(buffer[8..]);
            Source = Encoding.UTF8.GetString(buffer.Slice(12, sourceLen));
            int idx = 12 + sourceLen;
            int destinationLen = BinaryPrimitives.ReadInt32LittleEndian(buffer[idx..]);
            Destination = Encoding.UTF8.GetString(buffer.Slice(idx + 4, destinationLen));
            idx += 4 + destinationLen;
            Flags = (WorkloadFlags)BinaryPrimitives.ReadInt32LittleEndian(buffer[idx..]);
            Format = BinaryPrimitives.ReadInt32LittleEndian(buffer[(idx + 4)..]);
            MinSize = BinaryPrimitives.ReadInt32LittleEndian(buffer[(idx + 8)..]);
            MaxSize = BinaryPrimitives.ReadInt32LittleEndian(buffer[(idx + 12)..]);
            return idx + 16;
        }

        public readonly int Write(Span<byte> buffer)
        {
            BinaryPrimitives.WriteInt64LittleEndian(buffer, Id);
            int sourceLen = Encoding.UTF8.GetBytes(Source, buffer[12..]);
            BinaryPrimitives.WriteInt32LittleEndian(buffer[8..], sourceLen);
            int idx = 12 + sourceLen;
            int destinationLen = Encoding.UTF8.GetBytes(Destination, buffer[(idx + 4)..]);
            BinaryPrimitives.WriteInt32LittleEndian(buffer[idx..], destinationLen);
            idx += 4 + destinationLen;
            BinaryPrimitives.WriteInt32LittleEndian(buffer[idx..], (int)Flags);
            BinaryPrimitives.WriteInt32LittleEndian(buffer[(idx + 4)..], Format);
            BinaryPrimitives.WriteInt32LittleEndian(buffer[(idx + 8)..], MinSize);
            BinaryPrimitives.WriteInt32LittleEndian(buffer[(idx + 12)..], MaxSize);
            return idx + 16;
        }
    }
}