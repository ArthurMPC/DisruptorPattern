using DisruptorPattern;

var ringBuffer = new RingBuffer<string>(8);
int totalEventos = 20;

var consumidor = Task.Run(() =>
{
    long nextSequence = 0;
    int consumidos = 0;

    while (consumidos < totalEventos)
    {
        if (nextSequence <= ringBuffer.Cursor)
        {
            var evento = ringBuffer[nextSequence];
            Console.WriteLine($"[Consumidor] Lido seq {nextSequence}: {evento}");

            ringBuffer.MarkConsumed(nextSequence);
            nextSequence++;
            consumidos++;
            
            Thread.Sleep(100);
        }
        else
        {
            Thread.SpinWait(1);
        }
    }

    Console.WriteLine($"[Consumidor] Finalizou. Total: {consumidos}");
});

for (int i = 0; i < totalEventos; i++)
{
    long sequence = ringBuffer.Next(); // Bloqueia se buffer cheio
    ringBuffer.Publish(sequence, $"Evento {i}");
    Console.WriteLine($"[Produtor] Publicado seq {sequence}: Evento {i}");
}

Console.WriteLine("[Produtor] Finalizou publicação");

consumidor.Wait();
