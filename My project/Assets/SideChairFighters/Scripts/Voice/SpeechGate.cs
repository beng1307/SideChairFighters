using System;

namespace SCF
{
    // One 20 ms frame per call. Keep the start of quiet syllables, wait for
    // a real gap and submit just one complete segment to the decoder.
    public sealed class SpeechGate
    {
        public const int Samples = 320;
        const int LeadFrames = 8, MaxFrames = 200;
        readonly int quietFrames;
        readonly short[] lead = new short[LeadFrames * Samples];
        readonly short[] speech;
        int leadIndex, count, quiet;
        bool discard;
        double noise = 0.001;
        public double EndTime { get; private set; }

        public SpeechGate(bool english = false)
        {
            // Keep the negation with the command during a pause after "No, ...".
            quietFrames = english ? 25 : 21;
            speech = new short[(MaxFrames + LeadFrames + quietFrames) * Samples];
        }

        public void Clear()
        {
            Array.Clear(lead, 0, lead.Length);
            Array.Clear(speech, 0, speech.Length);
            leadIndex = count = quiet = 0;
            discard = false;
            noise = 0.001;
        }

        public short[] Read(short[] frame, double time)
        {
            double energy = 0;
            foreach (var sample in frame) energy += sample * sample;
            double rms = Math.Sqrt(energy / Samples) / 32768;
            // Slowly follow the noise floor, faster when the room gets quieter.
            noise += (rms - noise) * (rms < noise ? .15 : .005);
            double threshold = Math.Min(.055, Math.Max(.0035, noise * 2.6));
            bool loud = rms > threshold * (count == 0 ? 1 : .65);
            if (discard)
            {
                if (loud) quiet = 0;
                else if (++quiet >= quietFrames) Clear();
                return null;
            }
            if (count == 0 && !loud)
            {
                Array.Copy(frame, 0, lead, leadIndex, Samples);
                leadIndex = (leadIndex + Samples) % lead.Length;
                return null;
            }
            if (count == 0)
            {
                Array.Copy(lead, leadIndex, speech, 0, lead.Length - leadIndex);
                Array.Copy(lead, 0, speech, lead.Length - leadIndex, leadIndex);
                count = lead.Length;
            }
            if (loud) EndTime = time;
            quiet = loud ? 0 : quiet + 1;
            Array.Copy(frame, 0, speech, count, Samples);
            count += Samples;
            if (quiet >= quietFrames) return Finish();
            if (count >= speech.Length)
            {
                // Don't chop a conversation into accidental standalone commands.
                Clear();
                discard = true;
            }
            return null;
        }

        public short[] Finish()
        {
            short[] result = null;
            if (count >= (LeadFrames + quiet + 4) * Samples)
            {
                result = new short[count + Math.Max(0, 6 - quiet) * Samples];
                Array.Copy(speech, result, count);
            }
            Clear();
            return result;
        }

        // Input length represents 20 ms at the actual clip rate. Average all
        // samples and channels per output interval when downsampling.
        public static float Convert(float[] input, int channels, short[] output)
        {
            int frames = input.Length / channels;
            float peak = 0;
            for (int i = 0; i < Samples; i++)
            {
                int start = i * frames / Samples;
                int end = Math.Max(start + 1, (i + 1) * frames / Samples);
                float sum = 0;
                for (int p = start * channels; p < end * channels; p++)
                {
                    float sample = input[p];
                    peak = Math.Max(peak, Math.Abs(sample));
                    sum += sample;
                }
                float mono = sum / ((end - start) * channels);
                output[i] = (short)(Math.Min(1, Math.Max(-1, mono)) * 32767);
            }
            return Math.Min(1, peak);
        }
    }
}
