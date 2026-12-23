namespace WorkerShared
{
    using System.Buffers;
    using System.Net.Sockets;

    public class SendQueue : IDisposable
    {
        private readonly NetworkStream stream;
        private readonly Queue<ArraySegment<byte>> queue = new();
        private readonly Lock queueLock = new();
        private readonly SemaphoreSlim signal = new(0);
        private readonly Task sendTask;

        public SendQueue(NetworkStream stream)
        {
            this.stream = stream;
            sendTask = Task.Factory.StartNew(SendMessages, TaskCreationOptions.LongRunning);
        }

        public void Enqueue<T>(in T record) where T : IRecord
        {
            T value = record;
            var length = value.Length;
            var totalLength = IPCMessage.HeaderSize + length;
            var buffer = ArrayPool<byte>.Shared.Rent(totalLength);
            var span = buffer.AsSpan();
            IPCMessage message = new(value.Type, (uint)length);
            message.Write(span);
            value.Write(span[IPCMessage.HeaderSize..]);
            ArraySegment<byte> segment = new(buffer, 0, totalLength);
            Enqueue(segment);
        }

        public void EnqueueRaw(ReadOnlySpan<byte> data)
        {
            var buffer = ArrayPool<byte>.Shared.Rent(data.Length);
            data.CopyTo(buffer);
            ArraySegment<byte> segment = new(buffer, 0, data.Length);
            Enqueue(segment);
        }

        private void Enqueue(in ArraySegment<byte> segment)
        {
            lock (queueLock)
            {
                queue.Enqueue(segment);
            }
            signal.Release();
        }

        private bool TryDequeue(out ArraySegment<byte> segment)
        {
            lock (queueLock)
            {
                return queue.TryDequeue(out segment);
            }
        }

        private void SendMessages()
        {
            while (true)
            {
                signal.Wait();
                if (!TryDequeue(out var segment))
                {
                    return;
                }

                try
                {
                    stream.Write(segment.AsSpan());
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending message: {ex.Message}");
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(segment.Array!);
                }
            }
        }

        public void Dispose()
        {
            signal.Release();
            sendTask.Wait();
            signal.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
