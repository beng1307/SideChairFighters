using System;
using System.IO;
using System.Threading;

namespace SCF
{
    public sealed class SpeechWorker : IDisposable
    {
        readonly object sync = new object();
        readonly Thread thread;
        short[] pending;
        double pendingTime, resultTime;
        string result;
        int generation;
        bool closed;
        public volatile bool Ready;
        public volatile string Error;

        public SpeechWorker(Func<ILocalRecognizer> open)
        {
            thread = new Thread(() => Run(open)) { IsBackground = true, Name = "SCF Offline-Sprache" };
            thread.Start();
        }

        public void Submit(short[] segment, double endTime)
        {
            if (segment == null) return;
            lock (sync)
            {
                pending = segment;
                pendingTime = endTime;
                Monitor.Pulse(sync);
            }
        }

        public void Flush()
        {
            lock (sync)
            {
                generation++;
                pending = null;
                result = null;
            }
        }

        public string Take(out double endTime)
        {
            lock (sync)
            {
                endTime = resultTime;
                var text = result;
                result = null;
                return text;
            }
        }

        void Run(Func<ILocalRecognizer> open)
        {
            try
            {
                using (var recognizer = open())
                {
                    Ready = true;
                    while (true)
                    {
                        short[] segment;
                        double time;
                        int ticket;
                        lock (sync)
                        {
                            while (!closed && pending == null) Monitor.Wait(sync);
                            if (closed) return;
                            segment = pending;
                            pending = null;
                            ticket = generation;
                            time = pendingTime;
                        }
                        recognizer.Reset();
                        recognizer.Accept(segment);
                        var text = recognizer.Finish();
                        lock (sync)
                        {
                            // A round transition may have happened during decoding.
                            if (ticket != generation || closed) continue;
                            result = text;
                            resultTime = time;
                        }
                    }
                }
            }
            catch (InvalidDataException e) { Error = e.Message; }
            catch (DllNotFoundException) { Error = "Windows-Sprachbibliothek fehlt. ZIP erneut entpacken."; }
            catch (EntryPointNotFoundException) { Error = "Vosk-Version unpassend. ZIP erneut entpacken."; }
            catch (Exception) { Error = "Spracherkennung fehlgeschlagen. Mikrofon erneut aktivieren."; }
            finally { Ready = false; }
        }

        public void Dispose()
        {
            lock (sync)
            {
                closed = true;
                pending = null;
                result = null;
                Monitor.Pulse(sync);
            }
            thread.Join();
        }
    }
}
