using System;

namespace SkyCD.Plugin.FileFormat.Vvv.Exceptions;

public abstract class VvvMalformedException(string reason)
    : InvalidOperationException($"VVV export is malformed: {reason}")
{
}
