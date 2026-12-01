using System.IO;
using System.Net.Http.Headers;

namespace Straddle.Core;

/// <summary>
/// A class representing a binary stream of data with its associated (optional) file
/// name and content type.
/// </summary>
public sealed record class BinaryContent
{
    public required Stream Stream { get; init; }
    public string? FileName { get; init; }
    public MediaTypeHeaderValue ContentType { get; set; } = new("application/octet-stream");

    public static implicit operator BinaryContent(Stream stream) =>
        new()
        {
            Stream = stream,
            FileName = stream is FileStream fileStream ? Path.GetFileName(fileStream.Name) : null,
        };

    // Retry: a byte array converted here keeps its bytes, so each attempt can send a fresh stream
    // over them. Every attempt disposes its request message, and with it the stream it sent, so the
    // single stream `Stream` holds cannot be sent twice; a caller's own `Stream` is still sent as is.
    public static implicit operator BinaryContent(byte[] bytes)
    {
        var stream = new MemoryStream(bytes);
        return new()
        {
            Stream = stream,
            Bytes = bytes,
            BytesStream = stream,
        };
    }

    /// <summary>
    /// The bytes this content was converted from, or null when it was given a <see cref="Stream"/>.
    /// </summary>
    internal byte[]? Bytes { get; init; }

    /// <summary>
    /// The stream the byte array conversion made, which <see cref="Bytes"/> stands for only while
    /// <see cref="Stream"/> is still that instance: a <c>with { Stream = … }</c> copy carries both
    /// members along, and must send the stream it was given.
    /// </summary>
    internal Stream? BytesStream { get; init; }

    /// <summary>
    /// The stream one request attempt sends: a fresh one over <see cref="Bytes"/> when this content
    /// still holds the stream its conversion made, otherwise <see cref="Stream"/> itself.
    /// </summary>
    internal Stream AttemptStream() =>
        Bytes != null && ReferenceEquals(Stream, BytesStream)
            ? new MemoryStream(Bytes, writable: false)
            : Stream;
}
