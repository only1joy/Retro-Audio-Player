using System;
using NAudio.Dsp;
using NAudio.Wave;

namespace WinampPlayer
{
    public class SampleAggregator : ISampleProvider
    {
        public event EventHandler<FftEventArgs> FftCalculated;
        private ISampleProvider source;
        private Complex[] fftBuffer;
        private int fftPos;
        private int m;
        private int channels;

        public SampleAggregator(ISampleProvider source, int fftLength = 1024)
        {
            this.source = source;
            this.channels = source.WaveFormat.Channels;
            this.m = (int)Math.Log(fftLength, 2);
            this.fftBuffer = new Complex[fftLength];
        }

        private void Add(float value)
        {
            fftBuffer[fftPos].X = (float)(value * FastFourierTransform.HammingWindow(fftPos, fftBuffer.Length));
            fftBuffer[fftPos].Y = 0;
            fftPos++;
            if (fftPos >= fftBuffer.Length)
            {
                fftPos = 0;
                FastFourierTransform.FFT(true, m, fftBuffer);
                FftCalculated?.Invoke(this, new FftEventArgs(fftBuffer));
            }
        }

        public WaveFormat WaveFormat => source.WaveFormat;

        public int Read(float[] buffer, int offset, int count)
        {
            int samplesRead = source.Read(buffer, offset, count);
            for (int n = 0; n < samplesRead; n += channels)
            {
                float sample = 0;
                for (int ch = 0; ch < channels && n + ch < samplesRead; ch++)
                    sample += buffer[offset + n + ch];
                sample /= channels;
                Add(sample);
            }
            return samplesRead;
        }
    }

    public class FftEventArgs : EventArgs
    {
        public Complex[] Result { get; private set; }
        public FftEventArgs(Complex[] result) => Result = result;
    }
}