namespace SkyCD.Plugin.FileFormat.Vvv.Exceptions;

public sealed class VvvUnreadableBackupException()
    : VvvBackupMalformedException("the source stream is not readable");
