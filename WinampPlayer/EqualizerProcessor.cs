using System;
using NAudio.Dsp;
using NAudio.Wave;

namespace WinampPlayer
{
    public class EqualizerProcessor : ISampleProvider
    {
        private ISampleProvider sourceProvider;
        private BiQuadFilter[] filters;
        private float[] bandGains;
        private int sampleRate;
        private float[] centerFrequencies = { 60, 170, 310, 600, 1000, 3000, 6000, 12000, 14000, 16000 };
        private const float Q = 1.0f;

        public EqualizerProcessor(ISampleProvider sourceProvider)
        {
            this.sourceProvider = sourceProvider;
            this.sampleRate = sourceProvider.WaveFormat.SampleRate;
            this.bandGains = new float[10];
            this.filters = new BiQuadFilter[10];
            for (int i = 0; i < 10; i++)
                SetBandGain(i, 0);
        }

        public void SetBandGain(int band, float gainDb)
        {
            if (band < 0 || band >= 10) return;
            bandGains[band] = gainDb;
            float gainLinear = (float)Math.Pow(10, gainDb / 20.0);
            filters[band] = BiQuadFilter.PeakingEQ(sampleRate, centerFrequencies[band], Q, gainLinear);
        }

        public WaveFormat WaveFormat => sourceProvider.WaveFormat;

        public int Read(float[] buffer, int offset, int count)
        {
            int samplesRead = sourceProvider.Read(buffer, offset, count);
            for (int i = 0; i < samplesRead; i++)
            {
                float sample = buffer[offset + i];
                for (int band = 0; band < 10; band++)
                {
                    if (filters[band] != null && Math.Abs(bandGains[band]) > 0.01f)
                        sample = filters[band].Transform(sample);
                }
                buffer[offset + i] = sample;
            }
            return samplesRead;
        }
    }
}
