using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Wmt
{
    /// <summary>
    /// Runs a console process inside a Windows pseudo console (ConPTY).
    /// SFC, DISM, and similar tools suppress their in-place progress output
    /// when stdout is a pipe, so a real console is required to see the
    /// percentage while the scan is still running.
    /// </summary>
    internal static class ConsoleRunner
    {
        private const int ProcThreadAttributePseudoConsole = 0x00020016;
        private const uint ExtendedStartupInfoPresent = 0x00080000;
        private const uint Infinite = 0xFFFFFFFF;
        private static readonly bool supported = DetectSupport();

        /// <summary>
        /// Returned when the pseudo console could not be set up. The caller can
        /// fall back to plain pipe redirection in that case.
        /// </summary>
        public const int StartFailure = -1000000;

        public static bool IsSupported
        {
            get { return supported; }
        }

        public static int Run(string fileName, string arguments, Action<string> onLine, CancellationToken token)
        {
            if (token.IsCancellationRequested) return -2;

            IntPtr inputRead = IntPtr.Zero;
            IntPtr inputWrite = IntPtr.Zero;
            IntPtr outputRead = IntPtr.Zero;
            IntPtr outputWrite = IntPtr.Zero;
            IntPtr pseudoConsole = IntPtr.Zero;
            IntPtr attributes = IntPtr.Zero;
            ProcessInfo process = new ProcessInfo();
            bool started = false;
            int code = -1;
            Thread reader = null;

            try
            {
                if (!CreatePipe(out inputRead, out inputWrite, IntPtr.Zero, 0)) return StartFailure;
                if (!CreatePipe(out outputRead, out outputWrite, IntPtr.Zero, 0)) return StartFailure;

                Coord size = new Coord();
                size.X = 160;
                size.Y = 40;
                if (CreatePseudoConsole(size, inputRead, outputWrite, 0, out pseudoConsole) != 0) return StartFailure;

                IntPtr attributesSize = IntPtr.Zero;
                InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref attributesSize);
                attributes = Marshal.AllocHGlobal(attributesSize.ToInt32());
                if (!InitializeProcThreadAttributeList(attributes, 1, 0, ref attributesSize)) return StartFailure;
                if (!UpdateProcThreadAttribute(attributes, 0,
                    (IntPtr)ProcThreadAttributePseudoConsole,
                    pseudoConsole, (IntPtr)IntPtr.Size, IntPtr.Zero, IntPtr.Zero)) return StartFailure;

                StartupInfoEx startup = new StartupInfoEx();
                startup.StartupInfo.cb = Marshal.SizeOf(typeof(StartupInfoEx));
                startup.AttributeList = attributes;

                string commandLine = Quote(fileName) + " " + arguments;
                StringBuilder mutableCommand = new StringBuilder(commandLine);
                started = CreateProcess(null, mutableCommand, IntPtr.Zero, IntPtr.Zero, false,
                    ExtendedStartupInfoPresent, IntPtr.Zero, null, ref startup, out process);
                if (!started) return StartFailure;

                CloseHandle(inputRead);
                inputRead = IntPtr.Zero;
                CloseHandle(outputWrite);
                outputWrite = IntPtr.Zero;

                CancellationTokenRegistration registration = default(CancellationTokenRegistration);
                if (token.CanBeCanceled)
                {
                    int pid = process.ProcessId;
                    registration = token.Register(delegate { Runner.KillTree(pid); });
                }

                try
                {
                    reader = new Thread(delegate() { ReadOutput(outputRead, onLine); });
                    reader.IsBackground = true;
                    reader.Start();

                    WaitForSingleObject(process.Process, Infinite);
                    uint exitCode;
                    GetExitCodeProcess(process.Process, out exitCode);
                    code = token.IsCancellationRequested ? -2 : unchecked((int)exitCode);
                }
                finally
                {
                    registration.Dispose();
                    ClosePseudoConsole(pseudoConsole);
                    pseudoConsole = IntPtr.Zero;
                    if (reader != null) reader.Join(3000);
                }
            }
            catch (Exception ex)
            {
                code = started ? -1 : StartFailure;
                if (onLine != null) onLine("!" + ex.Message);
            }
            finally
            {
                if (pseudoConsole != IntPtr.Zero) ClosePseudoConsole(pseudoConsole);
                if (attributes != IntPtr.Zero)
                {
                    DeleteProcThreadAttributeList(attributes);
                    Marshal.FreeHGlobal(attributes);
                }
                if (started)
                {
                    CloseHandle(process.Thread);
                    CloseHandle(process.Process);
                }
                if (inputRead != IntPtr.Zero) CloseHandle(inputRead);
                if (inputWrite != IntPtr.Zero) CloseHandle(inputWrite);
                if (outputRead != IntPtr.Zero) CloseHandle(outputRead);
                if (outputWrite != IntPtr.Zero) CloseHandle(outputWrite);
            }

            return code;
        }

        private static void ReadOutput(IntPtr handle, Action<string> onLine)
        {
            TerminalText terminal = new TerminalText(onLine);
            try
            {
                Decoder decoder = Encoding.UTF8.GetDecoder();
                byte[] bytes = new byte[4096];
                char[] chars = new char[4096];
                uint read;
                while (ReadFile(handle, bytes, (uint)bytes.Length, out read, IntPtr.Zero) && read > 0)
                {
                    int count = decoder.GetChars(bytes, 0, (int)read, chars, 0);
                    terminal.Feed(chars, count);
                }
            }
            catch { }
            terminal.Flush();
        }

        private static string Quote(string value)
        {
            if (string.IsNullOrEmpty(value)) return "\"\"";
            if (value.IndexOf(' ') < 0 && value.IndexOf('\t') < 0) return value;
            return "\"" + value + "\"";
        }

        private static bool DetectSupport()
        {
            try
            {
                IntPtr module = GetModuleHandle("kernel32.dll");
                return module != IntPtr.Zero && GetProcAddress(module, "CreatePseudoConsole") != IntPtr.Zero;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Turns the VT stream produced by ConPTY into readable lines.
        /// Cursor repositioning is treated as a line boundary so SFC's
        /// in-place percentage updates are delivered while it runs.
        /// </summary>
        private sealed class TerminalText
        {
            private enum State
            {
                Normal,
                Escape,
                ControlSequence,
                OperatingSystem
            }

            private readonly Action<string> onLine;
            private readonly StringBuilder line = new StringBuilder();
            private State state = State.Normal;

            public TerminalText(Action<string> onLine)
            {
                this.onLine = onLine;
            }

            public void Feed(char[] chars, int count)
            {
                for (int i = 0; i < count; i++) Feed(chars[i]);
            }

            private void Feed(char c)
            {
                if (state == State.OperatingSystem)
                {
                    if (c == '\a') state = State.Normal;
                    else if (c == '\x1b') state = State.Escape;
                    return;
                }

                if (state == State.Escape)
                {
                    if (c == '[') state = State.ControlSequence;
                    else if (c == ']') state = State.OperatingSystem;
                    else state = State.Normal;
                    return;
                }

                if (state == State.ControlSequence)
                {
                    if (c >= '@' && c <= '~')
                    {
                        state = State.Normal;
                        if (c == 'H' || c == 'f' || c == 'J' || c == 'G' || c == 'd') Emit();
                    }
                    return;
                }

                if (c == '\x1b')
                {
                    state = State.Escape;
                    return;
                }
                if (c == '\r' || c == '\n')
                {
                    Emit();
                    return;
                }
                if (c == '\b')
                {
                    if (line.Length > 0) line.Length--;
                    if (line.ToString().IndexOf('%') >= 0) EmitCurrent();
                    return;
                }
                if (c == '\t')
                {
                    line.Append(' ');
                    return;
                }
                if (c < 0x20 || c == 0x7f) return;
                line.Append(c);
            }

            private void Emit()
            {
                if (line.Length == 0) return;
                string text = line.ToString().TrimEnd();
                line.Length = 0;
                if (text.Length > 0 && onLine != null) onLine(text);
            }

            private void EmitCurrent()
            {
                string text = line.ToString().TrimEnd();
                if (text.Length > 0 && onLine != null) onLine(text);
            }

            public void Flush()
            {
                Emit();
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Coord
        {
            public short X;
            public short Y;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct StartupInfo
        {
            public int cb;
            public string Reserved;
            public string Desktop;
            public string Title;
            public int X;
            public int Y;
            public int XSize;
            public int YSize;
            public int XCountChars;
            public int YCountChars;
            public int FillAttribute;
            public int Flags;
            public short ShowWindow;
            public short Reserved2Size;
            public IntPtr Reserved2;
            public IntPtr StandardInput;
            public IntPtr StandardOutput;
            public IntPtr StandardError;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct StartupInfoEx
        {
            public StartupInfo StartupInfo;
            public IntPtr AttributeList;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ProcessInfo
        {
            public IntPtr Process;
            public IntPtr Thread;
            public int ProcessId;
            public int ThreadId;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CreatePipe(out IntPtr readPipe, out IntPtr writePipe, IntPtr attributes, uint size);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern int CreatePseudoConsole(Coord size, IntPtr input, IntPtr output, uint flags, out IntPtr pseudoConsole);

        [DllImport("kernel32.dll")]
        private static extern void ClosePseudoConsole(IntPtr pseudoConsole);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool InitializeProcThreadAttributeList(IntPtr list, int count, int flags, ref IntPtr size);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool UpdateProcThreadAttribute(IntPtr list, uint flags, IntPtr attribute, IntPtr value, IntPtr size, IntPtr previous, IntPtr returnedSize);

        [DllImport("kernel32.dll")]
        private static extern void DeleteProcThreadAttributeList(IntPtr list);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool CreateProcess(string application, StringBuilder commandLine, IntPtr processAttributes, IntPtr threadAttributes, bool inheritHandles, uint flags, IntPtr environment, string currentDirectory, ref StartupInfoEx startup, out ProcessInfo process);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetExitCodeProcess(IntPtr process, out uint exitCode);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadFile(IntPtr file, byte[] buffer, uint toRead, out uint read, IntPtr overlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr handle);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
        private static extern IntPtr GetModuleHandle(string module);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern IntPtr GetProcAddress(IntPtr module, string name);
    }
}
