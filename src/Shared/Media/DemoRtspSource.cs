#if OPNX_LOCAL_SDK
using OPNX.Lib.Streaming.RTSP.Generic;
using OPNX.Lib.Common.Primitives.Media;
using OPNX.Lib.Streaming.RTSP;
using OPNX.Lib.Streaming.RTSP.Commons;
using OPNX.Lib.Streaming.RTSP.Messages;
using OPNX.Lib.Streaming.RTSP.RTP;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace OPNX.Samples.Shared;

// Self-generated baseline H.264 I_PCM pictures. No downloaded footage or encoder binary.
// This intentionally simple source tests real RTSP/RTP and decoding, not compression quality.
internal sealed class DemoRtspSource : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _stop = new();
    private readonly ConcurrentDictionary<TcpClient, byte> _clients = [];
    private readonly List<Task> _sessions = [];
    private readonly byte[] _sps = Sps();
    private readonly byte[] _pps = Pps();
    private readonly byte[][] _frames = Enumerable.Range(0, 12).Select(Picture).ToArray();
    private readonly Task _accept;
    public string Url { get; }

    public DemoRtspSource()
    {
        _listener.Start(2);
        Url = $"rtsp://127.0.0.1:{((IPEndPoint)_listener.LocalEndpoint).Port}/generated";
        _accept = AcceptAsync();
    }

    private async Task AcceptAsync()
    {
        try
        {
            while (!_stop.IsCancellationRequested)
            {
                var client = await _listener.AcceptTcpClientAsync(_stop.Token);
                if (_clients.Count >= 4) { client.Dispose(); continue; }
                _clients.TryAdd(client, 0);
                var session = StreamAsync(client);
                _sessions.Add(session);
                _ = session.ContinueWith(completed => _clients.TryRemove(client, out _), TaskScheduler.Default);
            }
        }
        catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
        catch (SocketException) when (_stop.IsCancellationRequested) { }
    }

    private async Task StreamAsync(TcpClient client)
    {
        using (client)
        using (var listener = new RtspListener(new RtspTcpTransport(client)))
        {
            bool playing = false;
            int channel = 0;
            listener.MessageReceivedAsync = async (_, args) =>
            {
                if (args.Message is not RtspRequest request) return;
                var response = request.CreateResponse();
                switch (request.RequestTyped)
                {
                    case RtspRequest.RequestType.OPTIONS:
                        response.Headers["Public"] = "OPTIONS, DESCRIBE, SETUP, PLAY, PAUSE, GET_PARAMETER, TEARDOWN";
                        break;
                    case RtspRequest.RequestType.DESCRIBE:
                        response.Headers["Content-Type"] = "application/sdp";
                        response.Headers["Content-Base"] = Url + "/";
                        response.Data = Encoding.ASCII.GetBytes($"v=0\r\no=- 1 1 IN IP4 127.0.0.1\r\ns=OPNX generated demo\r\nc=IN IP4 127.0.0.1\r\nt=0 0\r\na=control:*\r\nm=video 0 RTP/AVP 96\r\na=rtpmap:96 H264/90000\r\na=fmtp:96 packetization-mode=1;profile-level-id=42C014;sprop-parameter-sets={Convert.ToBase64String(_sps)},{Convert.ToBase64String(_pps)}\r\na=framerate:10\r\na=control:track1\r\n");
                        break;
                    case RtspRequest.RequestType.SETUP:
                        string transport = request.Headers.TryGetValue("Transport", out var value) ? value ?? "" : "";
                        var match = System.Text.RegularExpressions.Regex.Match(transport, @"interleaved=(\d+)-(\d+)");
                        if (!transport.Contains("RTP/AVP/TCP", StringComparison.OrdinalIgnoreCase) || !match.Success)
                            response.ReturnCode = 461;
                        else
                        {
                            channel = int.Parse(match.Groups[1].Value);
                            response.Headers["Transport"] = $"RTP/AVP/TCP;unicast;interleaved={channel}-{channel + 1}";
                            response.Session = "opnx-demo";
                        }
                        break;
                    case RtspRequest.RequestType.PLAY:
                        response.Session = "opnx-demo";
                        await listener.SendMessageAsync(response, _stop.Token);
                        Volatile.Write(ref playing, true);
                        return;
                    case RtspRequest.RequestType.PAUSE:
                    case RtspRequest.RequestType.TEARDOWN:
                        Volatile.Write(ref playing, false);
                        break;
                }
                await listener.SendMessageAsync(response, _stop.Token);
            };
            listener.Start();
            var maker = new RTPPacketMaker(96);
            uint timestamp = 0;
            int index = 0;
            try
            {
                using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(100));
                while (await timer.WaitForNextTickAsync(_stop.Token))
                {
                    if (!client.Connected) break;
                    if (!Volatile.Read(ref playing)) continue;
                    byte[][] nals = [_sps, _pps, _frames[index++ % _frames.Length]];
                    var packets = nals.SelectMany(n => maker.GetRTPPackets(CodecId.H264, timestamp, n)).Select(packet => packet.ToArray()).ToArray();
                    for (int i = 0; i < packets.Length; i++)
                    {
                        packets[i][1] = (byte)((packets[i][1] & 0x7f) | (i == packets.Length - 1 ? 0x80 : 0));
                        await listener.SendDataAsync(channel, packets[i]);
                    }
                    timestamp += 9000;
                }
            }
            catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
            catch (Exception error) when (error is IOException or SocketException or ObjectDisposedException) { }
        }
    }

    public async ValueTask DisposeAsync()
    {
        _stop.Cancel();
        _listener.Stop();
        foreach (var client in _clients.Keys) client.Close();
        await _accept;
        await Task.WhenAll(_sessions);
        _stop.Dispose();
    }

    private static byte[] Sps()
    {
        var b = new Bits(); b.Write(66, 8); b.Write(0xC0, 8); b.Write(20, 8);
        b.Ue(0); b.Ue(0); b.Ue(2); b.Ue(1); b.Write(0, 1);
        b.Ue(9); b.Ue(5); b.Write(1, 1); b.Write(1, 1); b.Write(0, 1); b.Write(0, 1);
        return b.Nal(0x67);
    }
    private static byte[] Pps()
    {
        var b = new Bits(); b.Ue(0); b.Ue(0); b.Write(0, 1); b.Write(0, 1); b.Ue(0);
        b.Ue(0); b.Ue(0); b.Write(0, 1); b.Write(0, 2); b.Ue(0); b.Ue(0); b.Ue(0);
        b.Write(1, 1); b.Write(0, 1); b.Write(0, 1); return b.Nal(0x68);
    }
    private static byte[] Picture(int frame)
    {
        var b = new Bits(); b.Ue(0); b.Ue(2); b.Ue(0); b.Write(0, 4); b.Ue(0);
        b.Write(0, 1); b.Write(0, 1); b.Ue(0); b.Ue(1);
        for (int my = 0; my < 6; my++) for (int mx = 0; mx < 10; mx++)
        {
            b.Ue(25); b.Align();
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++)
                b.Write((uint)(mx == frame % 10 ? 200 : 32 + my * 22), 8);
            for (int i = 0; i < 64; i++) b.Write(96, 8);
            for (int i = 0; i < 64; i++) b.Write(160, 8);
        }
        return b.Nal(0x65);
    }
    private sealed class Bits
    {
        private readonly List<byte> _bytes = [];
        private byte _value;
        private int _used;
        public void Write(uint value, int count)
        {
            for (int i = count - 1; i >= 0; i--)
            {
                _value = (byte)(((uint)_value << 1) | ((value >> i) & 1));
                if (++_used == 8) { _bytes.Add(_value); _used = 0; _value = 0; }
            }
        }
        public void Ue(uint value)
        {
            uint code = value + 1; int bits = 0;
            for (uint n = code; n != 0; n >>= 1) bits++;
            Write(0, bits - 1); Write(code, bits);
        }
        public void Align() { if (_used != 0) Write(0, 8 - _used); }
        public byte[] Nal(byte header)
        {
            Write(1, 1); Align();
            List<byte> result = [header]; int zeros = 0;
            foreach (byte value in _bytes)
            {
                if (zeros == 2 && value <= 3) { result.Add(3); zeros = 0; }
                result.Add(value); zeros = value == 0 ? zeros + 1 : 0;
            }
            return result.ToArray();
        }
    }
}

#else
namespace OPNX.Samples.Shared;
internal sealed class DemoRtspSource : IAsyncDisposable
{
    public string Url => "";
    public DemoRtspSource() => throw new NotSupportedException("Generated RTSP demo requires the current SDK build. Camera input remains available.");
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
#endif
