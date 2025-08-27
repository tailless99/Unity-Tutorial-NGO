using System;
using System.Text;
using UnityEngine;

public class Packet {
    public byte[] buffer { get; private set; }
    public int position { get; private set; }
    public short protocol_id { get; private set; }

    public Packet() {
        buffer = new byte[1024];
    }

    public Packet(byte[] buffer) {
        buffer = new byte[buffer.Length];
        Array.Copy(buffer, buffer, buffer.Length);
        position = buffer.Length;
    }

    public Packet(PROTOCOL protocol) {
        protocol_id = (short)protocol;
        Push(protocol_id);
    }

    public void RecordSize() {
        short body_size = (short)(position - Defines.HEADERSIZE);
        byte[] header = BitConverter.GetBytes(body_size);
        header.CopyTo(buffer, 0);
    }

    public void Push(short value) {
        byte[] data = BitConverter.GetBytes(value);
        data.CopyTo(buffer, position);
        position += data.Length;
    }

    public void Push(string value) {
        byte[] data = Encoding.UTF8.GetBytes(value);
        data.CopyTo(buffer, position);
        position += data.Length;
    }

    public void Push(byte value) {
        buffer[position] = value;
        position++;
    }

    public void Push(byte[] value) {
        value.CopyTo(buffer, position);
        position += value.Length;
    }
}