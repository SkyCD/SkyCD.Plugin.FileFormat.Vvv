namespace SkyCD.Plugin.FileFormat.Vvv.Exceptions;

public sealed class VvvRequiredBackupTableMissingException(string required)
    : VvvBackupMalformedException($"required table {required} is missing");
