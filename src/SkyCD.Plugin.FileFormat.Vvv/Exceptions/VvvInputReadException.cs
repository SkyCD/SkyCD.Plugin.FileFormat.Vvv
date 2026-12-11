namespace SkyCD.Plugin.FileFormat.Vvv.Exceptions;

public sealed class VvvInputReadException(string detail)
    : VvvMalformedException($"input cannot be read: {detail}");
