namespace SkyCD.Plugin.FileFormat.Vvv.Exceptions;

public sealed class VvvInvalidUtf8Exception(string detail)
    : VvvMalformedException($"input is not valid UTF-8: {detail}");
