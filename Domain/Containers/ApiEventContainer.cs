using Domain.Entities.Microservice;
using System.Runtime.CompilerServices;
using System.Threading.Channels;

/* ********************************************************************************************************          
# * Copyright © 2025 Arify Labs - All rights reserved.   
# * 
# * Info                  : Queue in Memory.
# *
# * By                    : Victor Jhampier Caxi Maquera
# * Email/Mobile/Phone    : victorjhampier@gmail.com | 968991*14
# *
# * Creation date         : 26/10/2025
# * 
# **********************************************************************************************************/

namespace Domain.Containers;

public sealed class ApiEventContainer : IDisposable
{
    private readonly Channel<MicroserviceApiEventEntity> _channel;
    private int _length; // contador aproximado
    private bool _disposed;
    private readonly int _capacity;
    private int capacity = 20; // Tiene que ser estatico para no saturar la memoria

    public ApiEventContainer(BoundedChannelFullMode fullMode = BoundedChannelFullMode.Wait)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        _capacity = capacity;

        var options = new BoundedChannelOptions(_capacity)
        {
            FullMode = fullMode,       // Wait | DropWrite | DropOldest | DropNewest
            SingleReader = false,      // múltiples consumidores
            SingleWriter = false       // múltiples productores
        };

        _channel = Channel.CreateBounded<MicroserviceApiEventEntity>(options);
    }

    // ---- Enqueue (async) con backpressure
    public async ValueTask<bool> PushAsync(MicroserviceApiEventEntity item, CancellationToken ct = default)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(item);
        
        while (await _channel.Writer.WaitToWriteAsync(ct).ConfigureAwait(false))
        {
            if (_channel.Writer.TryWrite(item))
            {
                System.Threading.Interlocked.Increment(ref _length);
                return true;
            }
        }
        return false;
    }

    public bool TryPush(MicroserviceApiEventEntity item)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(item);
        
        if (_channel.Writer.TryWrite(item))
        {
            System.Threading.Interlocked.Increment(ref _length);
            return true;
        }
        return false;
    }

    // ---- Dequeue (una unidad)
    public async ValueTask<MicroserviceApiEventEntity> PopAsync(CancellationToken ct = default)
    {
        var item = await _channel.Reader.ReadAsync(ct).ConfigureAwait(false);
        System.Threading.Interlocked.Decrement(ref _length);
        return item;
    }

    // ---- Consumo continuo (para BackgroundService)
    public async IAsyncEnumerable<MicroserviceApiEventEntity> ReadAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        while (await _channel.Reader.WaitToReadAsync(ct).ConfigureAwait(false))
        {
            while (_channel.Reader.TryRead(out var item))
            {
                System.Threading.Interlocked.Decrement(ref _length);
                yield return item;
            }
        }
    }

    // Señala que no se aceptarán más escrituras
    public void Complete() => _channel.Writer.TryComplete();

    // Estado útil para métricas/observabilidad
    public bool IsCompleted => _channel.Reader.Completion.IsCompleted;
    public int ApproxLength => System.Threading.Interlocked.CompareExchange(ref _length, 0, 0);

    // exposición de Reader/Writer si necesitas casos avanzados
    public ChannelReader<MicroserviceApiEventEntity> Reader => _channel.Reader;
    public ChannelWriter<MicroserviceApiEventEntity> Writer => _channel.Writer;

    // Dispose pattern para cleanup
    public void Dispose()
    {
        if (!_disposed)
        {
            Complete();
            _disposed = true;
        }
    }

    private void ThrowIfDisposed()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(ApiEventContainer));
    }
}