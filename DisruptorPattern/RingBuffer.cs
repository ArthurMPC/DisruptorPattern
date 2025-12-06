namespace DisruptorPattern;

public class RingBuffer<T>
{
    private readonly T[] _buffer;
    private readonly int _bufferMask;
    private long _cursor = -1;
    private long _consumerCursor = -1;
    
    public RingBuffer(int bufferSize)
    {
        if (bufferSize <= 0 || (bufferSize & (bufferSize - 1)) != 0)
        {
            throw new ArgumentException("Buffer size must be a positive power of 2");
        }

        _buffer = new T[bufferSize];
        _bufferMask = bufferSize - 1;
    }
    
    public int BufferSize => _buffer.Length;
    
    public long Cursor => Volatile.Read(ref _cursor);
    
    public long ConsumerCursor => Volatile.Read(ref _consumerCursor);
    
    public bool TryNext(out long sequence)
    {
        long current = Volatile.Read(ref _cursor);
        long next = current + 1;
        long wrapPoint = next - _buffer.Length;
        
        if (wrapPoint > Volatile.Read(ref _consumerCursor))
        {
            sequence = -1;
            return false;
        }
        
        sequence = Interlocked.Increment(ref _cursor);
        return true;
    }
    
    public long Next()
    {
        long sequence;
        while (!TryNext(out sequence))
        {
            Thread.SpinWait(1);
        }
        return sequence;
    }

    public void Publish(long sequence, T item)
    {
        _buffer[sequence & _bufferMask] = item;
    }
    
    public void MarkConsumed(long sequence)
    {
        Volatile.Write(ref _consumerCursor, sequence);
    }
    
    public T this[long sequence]
    {
        get => _buffer[sequence & _bufferMask];
        set => _buffer[sequence & _bufferMask] = value;
    }
}