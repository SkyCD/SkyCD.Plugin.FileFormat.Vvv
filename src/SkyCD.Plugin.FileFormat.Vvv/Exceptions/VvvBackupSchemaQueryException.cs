namespace SkyCD.Plugin.FileFormat.Vvv.Exceptions;

public sealed class VvvBackupSchemaQueryException(string detail)
    : VvvBackupMalformedException($"querying the VVV tables failed because the schema does not match a verified VVV backup. Details: {detail}");
