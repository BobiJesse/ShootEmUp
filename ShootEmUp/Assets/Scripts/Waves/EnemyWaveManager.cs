using System;
using System.Threading;
using UnityEngine;

public class EnemyWaveManager
{
    private readonly SOWaveSequence sequence;
    private readonly EnemyWavePlayer wavePlayer;
    private int currentWaveIndex;

    public int currentWave => currentWaveIndex + 1;

    public delegate void WaveHandler(int waveNumber);

    public static event WaveHandler OnWaveStarted;
    public static event WaveHandler OnAllWavesFinished;

    private CancellationTokenSource cancellation;

    public EnemyWaveManager(SOWaveSequence sequence, EnemyWavePlayer wavePlayer)
    {
        this.sequence = sequence;
        this.wavePlayer = wavePlayer;
    }

    public async Awaitable StartWaves()
    {
        if (sequence.Waves == null || sequence.Waves.Count == 0)
            return;

        cancellation = new CancellationTokenSource();
        CancellationToken token = cancellation.Token;

        try
        {
            while (!token.IsCancellationRequested)
            {
                for (currentWaveIndex = 0; currentWaveIndex < sequence.Waves.Count; currentWaveIndex++)
                {
                    EnemyWave wave = sequence.Waves[currentWaveIndex];

                    OnWaveStarted?.Invoke(currentWaveIndex);

                    await Awaitable.WaitForSecondsAsync(wave.delayBeforeWave, token);
                    await wavePlayer.PlayWave(wave, token);

                    OnAllWavesFinished?.Invoke(sequence.Waves.Count - 1);
                }
            }
        }
        catch (OperationCanceledException)
        {
            Debug.Log("Waves cancelled");
            return;
        }

    }

    public void StopWaves()
    {
        cancellation?.Cancel();
    }
}
