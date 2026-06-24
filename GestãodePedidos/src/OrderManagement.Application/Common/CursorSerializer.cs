using System;
using System.Buffers.Text;
using System.Text;

namespace OrderManagement.Application.Common;

public static class CursorSerializer
{
    public static string Serialize(DateTime createdAt, Guid id)
    {
        // Maximum size of "ticks:guid": ticks (long) takes at most 20 chars, ':' takes 1, guid takes 36. Total = 57 chars.
        Span<byte> utf8Bytes = stackalloc byte[128];
        
        long ticks = createdAt.Ticks;
        
        if (!Utf8Formatter.TryFormat(ticks, utf8Bytes, out int ticksWritten))
            throw new InvalidOperationException("Failed to format ticks.");
            
        utf8Bytes[ticksWritten] = (byte)':';
        int separatorOffset = ticksWritten + 1;
        
        if (!Utf8Formatter.TryFormat(id, utf8Bytes.Slice(separatorOffset), out int guidWritten))
            throw new InvalidOperationException("Failed to format guid.");
            
        int totalPlainBytes = separatorOffset + guidWritten;
        
        Span<byte> base64Bytes = stackalloc byte[Base64.GetMaxEncodedToUtf8Length(totalPlainBytes)];
        if (Base64.EncodeToUtf8(utf8Bytes.Slice(0, totalPlainBytes), base64Bytes, out _, out int base64Written) != System.Buffers.OperationStatus.Done)
            throw new InvalidOperationException("Failed to base64 encode.");
            
        return Encoding.UTF8.GetString(base64Bytes.Slice(0, base64Written));
    }

    public static (DateTime CreatedAt, Guid Id)? Deserialize(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor))
            return null;

        try
        {
            // Calculate size of base64 decoded buffer
            int maxDecodedLength = Base64.GetMaxDecodedFromUtf8Length(cursor.Length);
            Span<byte> base64Bytes = stackalloc byte[cursor.Length];
            int cursorBytesCount = Encoding.UTF8.GetBytes(cursor, base64Bytes);
            
            Span<byte> decodedBytes = stackalloc byte[maxDecodedLength];
            if (Base64.DecodeFromUtf8(base64Bytes, decodedBytes, out _, out int decodedWritten) != System.Buffers.OperationStatus.Done)
                return null;
                
            ReadOnlySpan<byte> plainSpan = decodedBytes.Slice(0, decodedWritten);
            int colonIndex = plainSpan.IndexOf((byte)':');
            if (colonIndex <= 0)
                return null;
                
            if (!Utf8Parser.TryParse(plainSpan.Slice(0, colonIndex), out long ticks, out _))
                return null;
                
            if (!Utf8Parser.TryParse(plainSpan.Slice(colonIndex + 1), out Guid id, out _))
                return null;
                
            return (new DateTime(ticks, DateTimeKind.Utc), id);
        }
        catch
        {
            return null;
        }
    }
}
